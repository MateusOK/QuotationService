using QuotationService.Application.Dto.Response;
using QuotationService.Application.Exceptions;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class GetQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;
    
    public GetQuotationUseCase(IQuotationRepository quotationRepository)
    {
        _quotationRepository = quotationRepository;
    }

    public async Task<QuotationResponse> ExecuteAsync(string id)
    {
        var quotation = await _quotationRepository.GetByIdAsync(id);

        if (quotation is null)
        {
            throw new QuotationNotFoundException(id);
        }
        return new QuotationResponse(quotation);
    }
    
}