using Application.Features.WorkOrders.Queries;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class WorkOrderMappingProfile : Profile
{
    public WorkOrderMappingProfile()
    {
        CreateMap<WorkOrder, WorkOrderDto>();
        CreateMap<OrderLine, OrderLineDto>()
            .ForMember(d => d.PriceAmount, opt => opt.MapFrom(s => s.Price.Amount))
            .ForMember(d => d.PriceCurrency, opt => opt.MapFrom(s => s.Price.Currency));
    }
}