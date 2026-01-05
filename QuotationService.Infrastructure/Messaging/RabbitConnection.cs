using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QuotationService.Application.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace QuotationService.Infrastructure.Messaging;

public class RabbitConnection : IRabbitConnection
{
    private readonly ConnectionFactory _factory;
    private IConnection? _connection;
    private readonly object _lock = new();
    private readonly ILogger<RabbitConnection> _logger;

    public RabbitConnection(IConfiguration configuration,  ILogger<RabbitConnection> logger)
    {
        _logger = logger;
        _factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"],
            UserName = configuration["RabbitMQ:UserName"],
            Password = configuration["RabbitMQ:Password"],
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };
    }
    
    public bool IsConnected => _connection is { IsOpen: true };

    public async Task<IChannel> CreateChannelAsync()
    {
        if (!IsConnected)
            await TryConnectAsync();
        return _connection!.CreateChannelAsync().Result;
    }

    public Task TryConnectAsync()
    {
        lock (_lock)
        {
            if (IsConnected) return Task.CompletedTask;
            var retries = 5;
            while (retries-- > 0)
            {
                try
                {
                    _logger.LogInformation("Connecting to RabbitMQ");
                    _connection = _factory.CreateConnectionAsync().GetAwaiter().GetResult();
                    _logger.LogInformation("Connected to RabbitMQ");
                    return Task.CompletedTask;
                }
                catch (Exception e) when (e is BrokerUnreachableException or SocketException)
                {
                    _logger.LogWarning("RabbitMQ connection failed. Retries left: {Retries}", retries);
                    Thread.Sleep(2000);
                }
            }
            throw new InvalidOperationException("Could not connect to RabbitMQ");
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection?.Dispose();
        }
    }
}