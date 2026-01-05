using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuotationService.Application.Interfaces;
using QuotationService.Application.UseCase;
using QuotationService.Domain.Repositories;
using QuotationService.Infrastructure.Data;
using QuotationService.Infrastructure.Messaging;
using QuotationService.Infrastructure.Repositories;

namespace QuotationService.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDbSettings"));
        services.AddSingleton<MongoDbContext>();
        services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();
        
        return services;
    }
    
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IQuotationRepository, QuotationRepository>();
        services.AddScoped<IProposalRepository, ProposalRepository>();

        return services;
    }
    
    public static IServiceCollection AddUseCases(this IServiceCollection services) 
    {
        services.AddScoped<CreateProposalUseCase>();
        services.AddScoped<CreateQuotationUseCase>();
        services.AddScoped<UpdateQuotationUseCase>();
        services.AddScoped<GetQuotationUseCase>();
        services.AddScoped<DeleteQuotationUseCase>();
        services.AddScoped<GetAllQuotationUseCase>();
        services.AddScoped<ApproveQuotationUseCase>();

        return services;
    }
}