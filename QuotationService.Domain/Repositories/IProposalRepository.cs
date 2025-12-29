using QuotationService.Domain.Entities;

namespace QuotationService.Domain.Repositories;

public interface IProposalRepository
{
    Task<Proposal> CreateProposalAsync(Proposal proposal);
    Task<Proposal> GetByIdAsync(string id);
}