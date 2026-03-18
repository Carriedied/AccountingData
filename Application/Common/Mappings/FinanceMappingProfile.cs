using Application.Features.Finances.Queries;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class FinanceMappingProfile : Profile
{
    public FinanceMappingProfile()
    {
        CreateMap<Transaction, TransactionDto>()
            .ForMember(d => d.Amount, opt => opt.MapFrom(s => s.Amount.Amount))
            .ForMember(d => d.Currency, opt => opt.MapFrom(s => s.Amount.Currency));
    }
}