using MongoDB.Driver;
using QuotationService.Domain.Entities;
using QuotationService.Domain.Repositories;
using QuotationService.Infrastructure.Data;

namespace QuotationService.Infrastructure.Repositories;

public class ProposalRepository : IProposalRepository
{
    
    private readonly IMongoCollection<Proposal> _proposals;
    
    public ProposalRepository(MongoDbContext context)
    {
        _proposals = context.GetCollection<Proposal>("Proposals");
        
    }
    
    public async Task<Proposal> CreateProposalAsync(Proposal proposal)
    {
        await  _proposals.InsertOneAsync(proposal);
        return proposal;
    }

    public async Task<Proposal> GetByIdAsync(string id)
    {
        return await _proposals.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Proposal>> GetAllAsync()
    {
        return await _proposals.Find(Builders<Proposal>.Filter.Empty).ToListAsync();
    }

    public async Task<Proposal> UpdateProposalAsync(Proposal proposal)
    {
        return await _proposals.FindOneAndReplaceAsync(x => x.Id == proposal.Id, proposal);
    }

    public async Task DeleteProposalAsync(string id)
    {
        await _proposals.DeleteOneAsync(x => x.Id == id);
    }
}