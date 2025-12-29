using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuotationService.Domain.Entities;

public class Proposal
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
    [BsonElement("QuotationId")] 
    public string QuotationId { get; set; }
    [BsonElement("TotalPrice")]
    public decimal TotalPrice { get; set; }
    [BsonElement("CreatedAt")]
    public DateTime CreatedAt { get; set; }
}