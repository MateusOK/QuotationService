using QuotationService.Application.Dto.Response;
using QuotationService.Application.Exceptions;
using QuotationService.Domain.Entities;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class CreateProposalUseCase
{
    private readonly IProposalRepository _proposalRepository;
    private readonly IQuotationRepository _quotationRepository;

    public CreateProposalUseCase(IProposalRepository proposalRepository, IQuotationRepository quotationRepository)
    {
        _proposalRepository = proposalRepository;
        _quotationRepository = quotationRepository;
    }
    
    public async Task<ProposalResponse> ExecuteAsync(string quotationId)
    {
        var quotation = await _quotationRepository.GetByIdAsync(quotationId);
        if (quotation == null)
            throw new QuotationNotFoundException(quotationId);

        var proposal = new Proposal
        {
            QuotationId = quotation.Id!,
            TotalPrice = quotation.TotalPrice,
            CreatedAt = DateTime.UtcNow
        };
        
        var response =  await _proposalRepository.CreateProposalAsync(proposal);
        return new ProposalResponse(response);
    }
}