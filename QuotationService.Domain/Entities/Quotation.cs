using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using QuotationService.Domain.Enums;

namespace QuotationService.Domain.Entities;

public class Quotation
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    [BsonElement("CustomerName")]
    public required string CustomerName { get; set; }
    
    [BsonElement("Quantity")]
    public int Quantity { get; set; }
    
    [BsonElement("UnitPrice")]
    public decimal UnitPrice { get; set; }
    
    [BsonElement("TotalPrice")]
    public decimal TotalPrice { get; set; }
    
    [BsonElement("Status")]
    public QuotationStatus Status { get; set; }
    
    [BsonElement("CreatedAt")]
    public DateTime CreatedAt { get; set; }
    
    [BsonElement("UpdatedAt")]
    public DateTime UpdatedAt { get; set; }
    
    public void CalculateTotalPrice()
    {
        TotalPrice = UnitPrice * Quantity;
    }
    
    public void Approve()
    {
        if (Status != QuotationStatus.Pending)
        {
            throw new InvalidOperationException("Only pending quotations can be approved.");
        }
        Status = QuotationStatus.Approved;
    }
}