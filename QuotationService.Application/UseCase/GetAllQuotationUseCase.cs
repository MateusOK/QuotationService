using QuotationService.Application.Dto.Response;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class GetAllQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;

    public GetAllQuotationUseCase(IQuotationRepository quotations)
    {
        _quotationRepository = quotations;
    }

    public async Task<IEnumerable<QuotationResponse>> ExecuteAsync()
    {
        var quotations = await _quotationRepository.GetALlAsync();
        return quotations.Select(x => new QuotationResponse(x));
    }
    
}