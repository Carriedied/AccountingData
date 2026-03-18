using Domain.Common;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Domain.Entities;

public class OrderLine : Entity, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public Guid OrderId { get; private set; }
    public string Description { get; private set; }
    public decimal Quantity { get; private set; }
    public Money Price { get; private set; }
    public decimal Discount { get; private set; }
    public string LineType { get; private set; }

    public decimal Total => (Quantity * Price.Amount) - Discount;

    private OrderLine()
    {
    }

    internal OrderLine(Guid tenantId, Guid orderId, string description, decimal qty, Money price, string type,
        decimal discount = 0)
    {
        if (qty <= 0) throw new DomainException("Количество должно быть больше нуля.");

        TenantId = tenantId;
        OrderId = orderId;
        Description = description;
        Quantity = qty;
        Price = price;
        LineType = type;
        Discount = discount;
    }
    
    internal void UpdateValues(decimal qty, Money price)
    {
        if (qty <= 0) throw new DomainException("Количество должно быть > 0");
        Quantity = qty;
        Price = price;
    }
}