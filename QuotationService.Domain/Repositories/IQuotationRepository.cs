using QuotationService.Domain.Entities;

namespace QuotationService.Domain.Repositories;

public interface IQuotationRepository
{
    Task<Quotation> CreateQuotationAsync(Quotation quotation);
    Task<Quotation> GetByIdAsync(string id);
    Task<IEnumerable<Quotation>> GetALlAsync();
    Task<Quotation> UpdateQuotationAsync(Quotation quotation);
    Task DeleteQuotationAsync(string id);
}