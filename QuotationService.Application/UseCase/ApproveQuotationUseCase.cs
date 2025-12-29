using QuotationService.Application.Events;
using QuotationService.Application.Exceptions;
using QuotationService.Application.Interfaces;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class ApproveQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;
    private readonly IEventPublisher _eventPublisher;
    
    public ApproveQuotationUseCase(IQuotationRepository quotationRepository, IEventPublisher eventPublisher)
    {
        _quotationRepository = quotationRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task ExecuteAsync(string quotationId)
    {
        var quotation = await _quotationRepository.GetByIdAsync(quotationId);
        
        if (quotation == null)
            throw new QuotationNotFoundException(quotationId);
        
        quotation.Approve();
        
        await _quotationRepository.UpdateQuotationAsync(quotation);
        
        var @event = new QuotationApprovedEvent(
            QuotationId: quotation.Id!,
            TotalPrice: quotation.TotalPrice,
            ApprovedAt: DateTime.UtcNow
        );
        await _eventPublisher.PublishAsync(@event);
    }
}