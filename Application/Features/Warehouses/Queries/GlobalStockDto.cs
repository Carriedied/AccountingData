namespace Application.Features.Warehouses.Queries;

public record GlobalStockDto(string SKU, string Name, decimal TotalQuantity, string Unit);