using QuotationService.Application.Dto.Request;
using QuotationService.Application.Dto.Response;
using QuotationService.Domain.Entities;
using QuotationService.Domain.Enums;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class CreateQuotationUseCase
{
    
    private readonly IQuotationRepository _quotationRepository;

    public CreateQuotationUseCase(IQuotationRepository quotationRepository)
    {
        _quotationRepository = quotationRepository;
    }

    public async Task<QuotationResponse> ExecuteAsync(CreateQuotationRequest request)
    {
        var quotation = new Quotation
        {
            CustomerName = request.CustomerName,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Status = QuotationStatus.Pending
        };
        
        quotation.CalculateTotalPrice();

        var response = await _quotationRepository.CreateQuotationAsync(quotation);
        
        return new QuotationResponse(response) ;

    }
    
}