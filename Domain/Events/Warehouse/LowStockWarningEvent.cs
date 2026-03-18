using Domain.Interfaces;

namespace Domain.Events.Warehouse;

public record LowStockWarningEvent(Guid WarehouseId, string SKU, decimal CurrentQty) : IDomainEvent;