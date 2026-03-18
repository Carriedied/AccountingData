using Domain.Common;
using Domain.Interfaces;

namespace Domain.Entities;

public class InventoryItem : Entity, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string SKU { get; private set; }
    public string Name { get; private set; }
    public decimal Quantity { get; private set; }
    public string Unit { get; private set; }
    public decimal MinThreshold { get; private set; }

    private InventoryItem()
    {
    }

    internal InventoryItem(Guid tenantId, Guid warehouseId, string name, string sku, string unit, decimal qty,
        decimal minThreshold)
    {
        TenantId = tenantId;
        WarehouseId = warehouseId;
        Name = name;
        SKU = sku;
        Unit = unit;
        Quantity = qty;
        MinThreshold = minThreshold;
    }

    internal void AdjustQuantity(decimal amount)
    {
        if (Quantity + amount < 0)
            throw new DomainException($"Недостаточно товара '{Name}' (SKU: {SKU}) на складе.");

        Quantity += amount;
    }
}