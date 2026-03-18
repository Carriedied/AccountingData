using MediatR;

namespace Application.Features.Warehouses.Commands.AdjustStock;

public record AdjustStockCommand(
    Guid WarehouseId, 
    string Name, 
    string SKU, 
    decimal Amount, 
    string Unit) : IRequest;