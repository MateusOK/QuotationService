using AutoMapper;
using FluentValidation;
using QuotationService.Application.Dto.Request;
using QuotationService.Application.Dto.Response;
using QuotationService.Application.Exceptions;
using QuotationService.Application.Interfaces;
using QuotationService.Domain.Enums;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class UpdateQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;
    private readonly IValidator<UpdateQuotationRequest> _validator;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;

    public UpdateQuotationUseCase(IQuotationRepository quotationRepository, IMapper mapper,
        IValidator<UpdateQuotationRequest> validator,  ICacheService cache)
    {
        _quotationRepository = quotationRepository;
        _mapper = mapper;
        _validator = validator;
        _cache = cache;
    }

    public async Task<QuotationResponse> ExecuteAsync(string id, UpdateQuotationRequest request)
    {
        
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);
        
        var quotation = await _quotationRepository.GetByIdAsync(id);
        if (quotation is null) throw new QuotationNotFoundException(id);

        if (quotation.Status == QuotationStatus.Approved)
            throw new InvalidOperationException("Cannot update a quotation that has already been approved.");
        
        _mapper.Map(request, quotation);
        
        quotation.UpdatedAt = DateTime.UtcNow;
        quotation.CalculateTotalPrice();
        
        await _quotationRepository.UpdateQuotationAsync(quotation);
        _cache.Remove($"quotation_{id}");
        return _mapper.Map<QuotationResponse>(quotation);
    }
}