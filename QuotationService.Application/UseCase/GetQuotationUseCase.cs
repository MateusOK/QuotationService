using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using QuotationService.Application.Dto.Response;
using QuotationService.Application.Exceptions;
using QuotationService.Application.Interfaces;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class GetQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;
    
    public GetQuotationUseCase(IQuotationRepository quotationRepository,  IMapper mapper, ICacheService cache)
    {
        _quotationRepository = quotationRepository;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<QuotationResponse> ExecuteAsync(string id)
    {
        var cacheKey = $"quotation_{id}";
        
        var cached = _cache.Get<QuotationResponse>(cacheKey);
        if (cached != null)
            return cached;

        var quotation = await _quotationRepository.GetByIdAsync(id);
        if (quotation == null)
            throw new QuotationNotFoundException(id);
        
        var response = _mapper.Map<QuotationResponse>(quotation);
        
        _cache.Set(cacheKey, response, TimeSpan.FromMinutes(5));
        
        return response;
    }
}