using System.Text;
using System.Text.Json;
using QuotationService.Application.Events;
using QuotationService.Application.Interfaces;
using QuotationService.Application.UseCase;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace QuotationService.Worker.Consumers;

public class QuotationApprovedConsumer : BackgroundService
{
    private readonly IRabbitConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<QuotationApprovedConsumer> _logger;
    private IChannel? _channel;
    private const string ExchangeName = "quotation.events";
    private const string QueueName = "quotation.approved.queue";
    private const string RoutingKey = "quotation.approved";

    public QuotationApprovedConsumer(IRabbitConnection connection, IServiceScopeFactory scopeFactory,  ILogger<QuotationApprovedConsumer> logger)
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                    _channel = await _connection.CreateChannelAsync();
                            
            
            const string dlxName = "quotation.events.dlx";
            const string dlqName = "quotation.approved.queue.dlq";

            await _channel.ExchangeDeclareAsync(dlxName, ExchangeType.Direct, true, cancellationToken: stoppingToken);
            await _channel.QueueDeclareAsync(dlqName, true, false, false, cancellationToken: stoppingToken);
            await _channel.QueueBindAsync(dlqName, dlxName, RoutingKey, cancellationToken: stoppingToken);
            
            IDictionary<string, object?> queueArgs = new Dictionary<string, object?>
            {
                { "x-dead-letter-exchange", dlxName },
                { "x-dead-letter-routing-key", RoutingKey }
            };
            
            await _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Direct, true, cancellationToken: stoppingToken);
            await _channel.QueueDeclareAsync(QueueName, true, false, false, arguments: queueArgs ,cancellationToken: stoppingToken);
            await _channel.QueueBindAsync(QueueName, ExchangeName, RoutingKey, cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                try
                {
                    var body = eventArgs.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var @event = JsonSerializer.Deserialize<QuotationApprovedEvent>(message);
                    
                    _logger.LogInformation("[Worker] Processing Quotation: {QuotationId}", @event?.QuotationId);

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var useCase = scope.ServiceProvider.GetRequiredService<CreateProposalUseCase>();
                        await useCase.ExecuteAsync(@event!.QuotationId);
                    }
                    
                    await _channel.BasicAckAsync(eventArgs.DeliveryTag, false, stoppingToken);
                    _logger.LogInformation("[Worker] Processed Quotation: {QuotationId}", @event?.QuotationId);
                }
                catch (Exception e)
                {
                    await _channel.BasicNackAsync(eventArgs.DeliveryTag, false, false, stoppingToken);
                    _logger.LogError(e, "Error processing message: {Message}", e.Message);
                }
            };
            
            await _channel.BasicConsumeAsync(QueueName, false, consumer, cancellationToken: stoppingToken);
            await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (Exception e)
            {
                _logger.LogError("Worker could not initialize RabbitMQ. Retrying in 10s...");
                await Task.Delay(10000, stoppingToken);
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel != null)
            await _channel.CloseAsync(cancellationToken: cancellationToken);

        await base.StopAsync(cancellationToken);
    }
}