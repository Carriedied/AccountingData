using Domain.Interfaces;

namespace Domain.Events.Warehouse;

public record StockAdjustedEvent(Guid WarehouseId, string SKU, decimal NewQty, decimal ChangeAmount) : IDomainEvent;