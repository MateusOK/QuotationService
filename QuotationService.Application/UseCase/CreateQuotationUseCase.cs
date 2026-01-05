using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using QuotationService.Application.Dto.Request;
using QuotationService.Application.Dto.Response;
using QuotationService.Domain.Entities;
using QuotationService.Domain.Enums;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class CreateQuotationUseCase
{
    
    private readonly IQuotationRepository _quotationRepository;
    private readonly IValidator<CreateQuotationRequest> _validator;
    private readonly IMapper _mapper;
    private  readonly ILogger<CreateQuotationUseCase> _logger;

    public CreateQuotationUseCase(IQuotationRepository quotationRepository, IMapper mapper,
        IValidator<CreateQuotationRequest> validator,  ILogger<CreateQuotationUseCase> logger)
    {
        _quotationRepository = quotationRepository;
        _mapper = mapper;
        _validator = validator;
        _logger = logger;
    }

    public async Task<QuotationResponse> ExecuteAsync(CreateQuotationRequest request)
    {
        _logger.LogInformation("Creating quotation: {request}", request);
        try
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid) throw  new ValidationException(validationResult.Errors);
        
            var quotation = _mapper.Map<Quotation>(request);
        
            quotation.CreatedAt = DateTime.UtcNow;
            quotation.UpdatedAt = DateTime.UtcNow;
            quotation.CalculateTotalPrice();

            await _quotationRepository.CreateQuotationAsync(quotation);
            _logger.LogInformation("Quotation created");
            return _mapper.Map<QuotationResponse>(quotation);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error creating quotation: {request}", request);
            throw;
        }
    }
}