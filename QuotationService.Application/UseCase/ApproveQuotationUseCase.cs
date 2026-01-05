using Microsoft.Extensions.Logging;
using QuotationService.Application.Events;
using QuotationService.Application.Exceptions;
using QuotationService.Application.Interfaces;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class ApproveQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ICacheService _cache;
    private readonly ILogger<ApproveQuotationUseCase> _logger;
    
    public ApproveQuotationUseCase(IQuotationRepository quotationRepository, IEventPublisher eventPublisher,  ICacheService cache,  ILogger<ApproveQuotationUseCase> logger)
    {
        _quotationRepository = quotationRepository;
        _eventPublisher = eventPublisher;
        _cache = cache;
        _logger = logger;
    }

    public async Task ExecuteAsync(string quotationId)
    {
        _logger.LogInformation("Initializing quotation approval: {QuotationId}", quotationId);
        try
        {
            var quotation = await _quotationRepository.GetByIdAsync(quotationId);
            if (quotation == null)
                throw new QuotationNotFoundException(quotationId);
        
            quotation.Approve();
        
            await _quotationRepository.UpdateQuotationAsync(quotation);
            _cache.Remove($"quotation_{quotationId}");
            _logger.LogInformation("Quotation approved: {QuotationId}", quotationId);
            
            var @event = new QuotationApprovedEvent(
                QuotationId: quotation.Id!,
                TotalPrice: quotation.TotalPrice,
                ApprovedAt: DateTime.UtcNow
            );
            await _eventPublisher.PublishAsync(@event);
            _logger.LogInformation("Approval event published for Quotation: {QuotationId}", quotationId);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An exception occurred: {Message}", e.Message);
            throw;
        }
    }
}