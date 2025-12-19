using QuotationService.Application.Dto.Request;
using QuotationService.Application.Dto.Response;
using QuotationService.Application.Exceptions;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class UpdateQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;

    public UpdateQuotationUseCase(IQuotationRepository quotationRepository)
    {
        _quotationRepository = quotationRepository;
    }

    public async Task<QuotationResponse> ExecuteAsync(string id, UpdateQuotationRequest request)
    {
        var quotation = await _quotationRepository.GetByIdAsync(id);
        if (quotation is null)
        {
            throw new QuotationNotFoundException(id);
        }
        
        quotation.CustomerName = request.CustomerName;
        quotation.Quantity =  request.Quantity;
        quotation.UnitPrice = request.UnitPrice;
        quotation.UpdatedAt = DateTime.UtcNow;
        quotation.CalculateTotalPrice();
        
        await _quotationRepository.UpdateQuotationAsync(quotation);
        return new QuotationResponse(quotation);

    }
}