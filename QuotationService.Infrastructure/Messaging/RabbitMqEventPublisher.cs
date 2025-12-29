using System.Text;
using System.Text.Json;
using QuotationService.Application.Interfaces;
using RabbitMQ.Client;

namespace QuotationService.Infrastructure;

public class RabbitMqEventPublisher : IEventPublisher, IAsyncDisposable
{
    private readonly IConnection _connection;
    private IChannel? _channel;
    private const string ExchangeName = "quotation.events";
    
    public RabbitMqEventPublisher(IConnection connection)
    {
        _connection = connection;
    }
    
    private async Task EnsureChannelAsync()
    {
        if (_channel == null)
        {
            _channel = await _connection.CreateChannelAsync();
            await _channel.ExchangeDeclareAsync(exchange: ExchangeName, type: ExchangeType.Direct, durable: true);
        }
    }

    public async Task PublishAsync<T>(T @event)
    {
        await EnsureChannelAsync();

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));
        
        await _channel!.BasicPublishAsync(
            exchange: ExchangeName,
            routingKey: "quotation.approved",
            body: body
        );
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel != null) await _channel.CloseAsync();
    }
}