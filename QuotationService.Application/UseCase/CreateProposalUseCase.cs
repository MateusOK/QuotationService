using AutoMapper;
using Microsoft.Extensions.Logging;
using QuotationService.Application.Exceptions;
using QuotationService.Domain.Entities;
using QuotationService.Domain.Repositories;

namespace QuotationService.Application.UseCase;

public class CreateProposalUseCase
{
    private readonly IProposalRepository _proposalRepository;
    private readonly IQuotationRepository _quotationRepository;
    private readonly IMapper _mapper;
    private  readonly ILogger<CreateProposalUseCase> _logger;

    public CreateProposalUseCase(IProposalRepository proposalRepository, IQuotationRepository quotationRepository, IMapper mapper,  ILogger<CreateProposalUseCase> logger)
    {
        _proposalRepository = proposalRepository;
        _quotationRepository = quotationRepository;
        _mapper = mapper;
        _logger = logger;
    }
    
    public async Task ExecuteAsync(string quotationId)
    {
        _logger.LogInformation("Creating proposal for quotation: {quotationId}", quotationId);
        try
        {
            var quotation = await _quotationRepository.GetByIdAsync(quotationId);
            if (quotation == null)
                throw new QuotationNotFoundException(quotationId);

            var proposal = _mapper.Map<Proposal>(quotation);
            proposal.CreatedAt = DateTime.Now;
        
            await _proposalRepository.CreateProposalAsync(proposal);
            _logger.LogInformation("Proposal created for quotation: {quotationId}", quotationId);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An exception occurred: {Message}", e.Message);
            throw;
        }
    }
}