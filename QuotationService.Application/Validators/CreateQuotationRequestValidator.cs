using FluentValidation;
using QuotationService.Application.Dto.Request;

namespace QuotationService.Application.Validators;

public class CreateQuotationRequestValidator : AbstractValidator<CreateQuotationRequest>
{
    public CreateQuotationRequestValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Customer Name is required.");
        RuleFor(x => x.Quantity)
            .NotEmpty().GreaterThan(0).WithMessage("Quantity is required and should be greater than zero.");
        RuleFor(x => x.UnitPrice)
            .NotEmpty().GreaterThan(0).WithMessage("Unit Price is required and should be greater than zero.");
    }
}