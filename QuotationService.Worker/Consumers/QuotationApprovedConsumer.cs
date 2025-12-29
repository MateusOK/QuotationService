using System.ComponentModel;
using System.Text;
using System.Text.Json;
using QuotationService.Application.Events;
using QuotationService.Application.UseCase;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace QuotationService.Worker.Consumers;

public class QuotationApprovedConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;
    private IChannel? _channel;
    private const string ExchangeName = "quotation.events";
    private const string QueueName = "quotation.approved.queue";
    private const string RoutingKey = "quotation.approved";

    public QuotationApprovedConsumer(IConnection connection, IServiceScopeFactory scopeFactory)
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);
        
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
                
                Console.WriteLine($"[Worker] Processing Quotation: {@event?.QuotationId}");

                using (var scope = _scopeFactory.CreateScope())
                {
                    var useCase = scope.ServiceProvider.GetRequiredService<CreateProposalUseCase>();
                    await useCase.ExecuteAsync(@event!.QuotationId);
                }
                
                await _channel.BasicAckAsync(eventArgs.DeliveryTag, false, stoppingToken);
                Console.WriteLine($"[Worker] Processed Quotation: {@event?.QuotationId}");
            }
            catch (Exception e)
            {
                await _channel.BasicNackAsync(eventArgs.DeliveryTag, false, false, stoppingToken);
                Console.WriteLine($"[Worker] Error processing message: {e.Message}");
            }
        };
        
        await _channel.BasicConsumeAsync(QueueName, false, consumer, cancellationToken: stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel != null)
            await _channel.CloseAsync(cancellationToken: cancellationToken);

        await base.StopAsync(cancellationToken);
    }
}