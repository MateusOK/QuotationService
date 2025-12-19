using Microsoft.Extensions.Options;
using MongoDB.Driver;
using QuotationService.Domain.Entities;
using QuotationService.Domain.Repositories;
using QuotationService.Infrastructure.Data;

namespace QuotationService.Infrastructure.Repositories;

public class QuotationRepository : IQuotationRepository
{
    
    private readonly IMongoCollection<Quotation> _quotations;

    public QuotationRepository(MongoDbContext context)
    {
        _quotations = context.GetCollection<Quotation>("Quotations");
        
    }
    
    public async Task<Quotation> CreateQuotationAsync(Quotation quotation)
    {
        await _quotations.InsertOneAsync(quotation);
        return quotation;
    }

    public async Task<Quotation> GetByIdAsync(string id)
    {
        return await _quotations.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Quotation>> GetALlAsync()
    {
        return await _quotations.Find(Builders<Quotation>.Filter.Empty).ToListAsync();
    }

    public async Task<Quotation> UpdateQuotationAsync(Quotation quotation)
    {
        return await _quotations.FindOneAndReplaceAsync(x => x.Id == quotation.Id, quotation);
    }

    public async Task DeleteQuotationAsync(string id)
    {
        await _quotations.DeleteOneAsync(x => x.Id == id);
    }
}