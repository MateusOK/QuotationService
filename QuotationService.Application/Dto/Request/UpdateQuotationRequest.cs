namespace QuotationService.Application.Dto.Request;

public record UpdateQuotationRequest(
    
    string CustomerName,
    int Quantity,
    decimal UnitPrice
);