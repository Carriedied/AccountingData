using Domain.Interfaces;

namespace Domain.Events;

public record LowStockReachedEvent(Guid WarehouseId, Guid ItemId, string SKU, decimal CurrentQty) : IDomainEvent;