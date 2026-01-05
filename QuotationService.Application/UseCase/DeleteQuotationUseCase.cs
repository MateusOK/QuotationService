using Microsoft.Extensions.Logging;
using QuotationService.Application.Exceptions;
using QuotationService.Application.Interfaces;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class DeleteQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;
    private readonly ICacheService _cache;
    private readonly ILogger<DeleteQuotationUseCase> _logger;

    public DeleteQuotationUseCase(IQuotationRepository quotationRepository,  ICacheService cache,  ILogger<DeleteQuotationUseCase> logger)
    {
        _quotationRepository = quotationRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task ExecuteAsync(string id)
    {
        try
        {
            var quotation = await _quotationRepository.GetByIdAsync(id);

            if (quotation is null)
            {
                throw new QuotationNotFoundException(id);
            }
            await _quotationRepository.DeleteQuotationAsync(id);
            _logger.LogInformation("Quotation {quotationId} deleted", id);
            _cache.Remove($"quotation_{id}");    
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error deleting quotation: {id}", id);
            throw;
        }
    }
}