using MediatR;

namespace Application.Features.Warehouses.Queries.GetWarehouseStock;

public record GetWarehouseStockQuery(Guid WarehouseId) : IRequest<WarehouseDto>;