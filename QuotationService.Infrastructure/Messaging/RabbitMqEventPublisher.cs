using System.Text;
using System.Text.Json;
using QuotationService.Application.Interfaces;
using RabbitMQ.Client;

namespace QuotationService.Infrastructure.Messaging;

public class RabbitMqEventPublisher : IEventPublisher
{
    private readonly IRabbitConnection _connection;
    private const string ExchangeName = "quotation.events";
    
    public RabbitMqEventPublisher(IRabbitConnection connection)
    {
        _connection = connection;
    }
    public async Task PublishAsync<T>(T @event)
    {
        await using var channel = await _connection.CreateChannelAsync();
        
        await channel.ExchangeDeclareAsync(exchange: ExchangeName, type: ExchangeType.Direct, durable: true);
        
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));
        
        await channel.BasicPublishAsync(
            exchange: ExchangeName,
            routingKey: "quotation.approved",
            mandatory: false,
            basicProperties: new BasicProperties(),
            body: body
        );
    }
}