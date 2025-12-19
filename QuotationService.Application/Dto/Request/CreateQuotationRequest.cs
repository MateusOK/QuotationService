namespace QuotationService.Application.Dto.Request;

public record CreateQuotationRequest(
    
    string CustomerName,
    int Quantity,
    decimal UnitPrice
);