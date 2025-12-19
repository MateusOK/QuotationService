using QuotationService.Application.Exceptions;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class DeleteQuotationUseCase
{
    private readonly IQuotationRepository _quotationRepository;

    public DeleteQuotationUseCase(IQuotationRepository quotationRepository)
    {
        _quotationRepository = quotationRepository;
    }

    public async Task ExecuteAsync(string id)
    {
        var quotation = await _quotationRepository.GetByIdAsync(id);

        if (quotation is null)
        {
            throw new QuotationNotFoundException(id);
        }
        await _quotationRepository.DeleteQuotationAsync(id);
    }
    
}