using RabbitMQ.Client;

namespace QuotationService.Application.Interfaces;

public interface IRabbitConnection: IDisposable
{
        Task<IChannel> CreateChannelAsync();
        bool IsConnected { get; }
        Task TryConnectAsync();
}