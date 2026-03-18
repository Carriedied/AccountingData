namespace Application.Features.Warehouses.Queries;

public record WarehouseDto(
    Guid Id,
    string Name,
    List<InventoryItemDto> Items);