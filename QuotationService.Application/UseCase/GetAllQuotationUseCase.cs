using AutoMapper;
using QuotationService.Application.Dto.Response;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class GetAllQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;
    private  readonly IMapper _mapper;

    public GetAllQuotationUseCase(IQuotationRepository quotations, IMapper mapper)
    {
        _quotationRepository = quotations;
        _mapper = mapper;
    }

    public async Task<IEnumerable<QuotationResponse>> ExecuteAsync()
    {
        var quotations = await _quotationRepository.GetALlAsync();
        return quotations.Select(x => _mapper.Map<QuotationResponse>(x));
    }
    
}