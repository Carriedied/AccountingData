using Domain.Common;
using Domain.Events.Warehouse;
using Domain.Interfaces;

namespace Domain.Entities;

public class Warehouse : AggregateRoot, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }

    private readonly List<InventoryItem> _items = new();
    public IReadOnlyCollection<InventoryItem> Items => _items.AsReadOnly();

    private Warehouse()
    {
    }

    public Warehouse(Guid tenantId, string name)
    {
        TenantId = tenantId;
        Name = name;
    }

    public void AdjustStock(string name, string sku, decimal amount, string unit, decimal minThreshold = 10)
    {
        var item = _items.FirstOrDefault(x => x.SKU == sku);

        if (item == null)
        {
            if (amount < 0)
                throw new DomainException($"Товар с SKU {sku} не найден. Нельзя списать несуществующий товар.");

            item = new InventoryItem(TenantId, Id, name, sku, unit, amount, minThreshold);
            _items.Add(item);
        }
        else
        {
            item.AdjustQuantity(amount);
        }

        AddDomainEvent(new StockAdjustedEvent(Id, sku, item.Quantity, amount));

        if (amount < 0 && item.Quantity <= item.MinThreshold)
        {
            AddDomainEvent(new LowStockWarningEvent(Id, sku, item.Quantity));
        }
    }
    
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new DomainException("Название склада не может быть пустым.");

        Name = newName;
    }
}