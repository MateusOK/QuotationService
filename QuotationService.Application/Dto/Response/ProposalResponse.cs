using QuotationService.Domain.Entities;

namespace QuotationService.Application.Dto.Response;

public record ProposalResponse(
    string Id,
    string QuotationId,
    decimal TotalPrice,
    DateTime CreatedAt
)
{
    public ProposalResponse(Proposal proposal)
        : this(
            proposal.Id,
            proposal.QuotationId,
            proposal.TotalPrice,
            proposal.CreatedAt
        )
    {
    }
}    