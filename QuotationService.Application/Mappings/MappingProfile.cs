using AutoMapper;
using QuotationService.Application.Dto.Request;
using QuotationService.Application.Dto.Response;
using QuotationService.Domain.Entities;

namespace QuotationService.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateQuotationRequest, Quotation>();
        CreateMap<Quotation, QuotationResponse>();
        CreateMap<UpdateQuotationRequest, Quotation>();
        CreateMap<Quotation, Proposal>();
    }
}