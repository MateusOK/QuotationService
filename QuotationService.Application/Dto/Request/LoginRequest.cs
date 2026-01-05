namespace QuotationService.Application.Dto.Request;

public record LoginRequest(
    string Email,
    string Password
);