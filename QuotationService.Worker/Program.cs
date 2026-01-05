using QuotationService.Application.Interfaces;
using QuotationService.Application.Mappings;
using QuotationService.Infrastructure.DependencyInjection;
using QuotationService.Infrastructure.Messaging;
using QuotationService.Worker.Consumers;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = Host.CreateApplicationBuilder(args);

    builder.Services.AddSerilog();

    builder.Services.AddSingleton<IRabbitConnection, RabbitConnection>();

    builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddRepositories();
    builder.Services.AddUseCases();

    builder.Services.AddHostedService<QuotationApprovedConsumer>();

    var host = builder.Build();
    host.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Worker terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}