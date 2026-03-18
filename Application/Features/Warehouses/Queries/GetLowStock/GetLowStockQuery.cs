using MediatR;

namespace Application.Features.Warehouses.Queries.GetLowStock;

public record GetLowStockQuery : IRequest<List<InventoryItemDto>>;