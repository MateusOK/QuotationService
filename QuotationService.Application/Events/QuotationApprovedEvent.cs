namespace QuotationService.Application.Events;

public record QuotationApprovedEvent(
    string  QuotationId,
    decimal TotalPrice,
    DateTime ApprovedAt
);