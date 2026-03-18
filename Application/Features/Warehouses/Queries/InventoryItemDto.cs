namespace Application.Features.Warehouses.Queries;

public record InventoryItemDto(
    Guid Id,
    string SKU,
    string Name,
    decimal Quantity,
    string Unit);