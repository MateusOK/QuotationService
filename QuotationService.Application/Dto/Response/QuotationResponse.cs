using QuotationService.Domain.Enums;

namespace QuotationService.Application.Dto.Response;

public record QuotationResponse(
    string Id,
    string CustomerName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    QuotationStatus Status
);