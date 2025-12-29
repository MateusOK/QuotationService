using QuotationService.Infrastructure.DependencyInjection;
using QuotationService.Worker.Consumers;
using RabbitMQ.Client;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IConnection>(sṕ =>
{
    var factory = new ConnectionFactory() { HostName = "localhost" };
    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddUseCases();

builder.Services.AddHostedService<QuotationApprovedConsumer>();
var host = builder.Build();
host.Run();