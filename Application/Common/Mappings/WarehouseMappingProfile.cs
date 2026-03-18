using Application.Features.Warehouses.Queries;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class WarehouseMappingProfile : Profile
{
    public WarehouseMappingProfile()
    {
        CreateMap<Warehouse, WarehouseDto>();
        CreateMap<InventoryItem, InventoryItemDto>();
    }
}