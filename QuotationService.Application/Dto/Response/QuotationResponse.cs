using QuotationService.Domain.Entities;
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
    QuotationStatus quotationStatus
)
{
    public QuotationResponse(Quotation quotation)
        : this(
            quotation.Id,
            quotation.CustomerName,
            quotation.Quantity,
            quotation.UnitPrice,
            quotation.TotalPrice,
            quotation.CreatedAt,
            quotation.UpdatedAt,
            quotation.Status
        )
    {
    }
}