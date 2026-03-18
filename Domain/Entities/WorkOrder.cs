using Domain.Common;
using Domain.Events.Orders;
using Domain.Interfaces;
using Domain.ValueObjects;
using OrderClosedEvent = Domain.Events.OrderClosedEvent;

namespace Domain.Entities;

public class WorkOrder : AggregateRoot, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid AssetId { get; private set; }
    public string OrderNumber { get; private set; }
    public string Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    private readonly List<OrderLine> _lines = new();
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

    private WorkOrder()
    {
    }

    public WorkOrder(Guid tenantId, Guid assetId, Guid customerId, string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new DomainException("Номер заказа обязателен.");
        
        if (customerId == Guid.Empty)
            throw new DomainException("Клиент обязателен для создания заказа.");

        TenantId = tenantId;
        AssetId = assetId;
        CustomerId = customerId;
        OrderNumber = number;
        Status = "Draft";

        AddDomainEvent(new OrderCreatedEvent(Id, TenantId, number));
    }

    public void AddLine(string description, decimal qty, Money price, string type, decimal discount = 0)
    {
        if (Status != "Draft")
            throw new DomainException("Нельзя добавлять строки в заказ, который уже в работе или закрыт.");

        var line = new OrderLine(TenantId, Id, description, qty, price, type, discount);
        _lines.Add(line);

        RecalculateTotal();

        AddDomainEvent(new OrderLineAddedEvent(Id, TenantId, description, qty, price, type));
    }

    public void RemoveLine(Guid lineId)
    {
        if (Status != "Draft") 
            throw new DomainException("Нельзя изменять состав утвержденного заказа.");

        var line = _lines.FirstOrDefault(x => x.Id == lineId);
        if (line == null) throw new DomainException("Строка заказа не найдена.");

        _lines.Remove(line);
        RecalculateTotal();
    }

    public void UpdateLine(Guid lineId, decimal newQty, Money newPrice)
    {
        if (Status != "Draft") 
            throw new DomainException("Нельзя менять состав утвержденного заказа.");

        var line = _lines.FirstOrDefault(x => x.Id == lineId);
        if (line == null) throw new DomainException("Строка заказа не найдена.");

        // Вызываем внутренний метод обновления самой строки
        line.UpdateValues(newQty, newPrice);

        // Обязательно пересчитываем общую сумму заказа
        RecalculateTotal();
    }
    
    public void ChangeStatus(string newStatus)
    {
        if (Status == newStatus) return;

        var oldStatus = Status;
        Status = newStatus;
        
        AddDomainEvent(new OrderStatusChangedEvent(Id, oldStatus, newStatus));
        
        if (newStatus == "Closed")
            AddDomainEvent(new OrderClosedEvent(Id, TenantId, TotalAmount));
    }

    public void CloseOrder()
    {
        if (Status == "Closed") return;
        
        if (!_lines.Any()) 
            throw new DomainException("Нельзя закрыть пустой заказ. Добавьте хотя бы одну работу или товар.");
        
        ChangeStatus("Closed");
    }
    
    public void UpdateInfo(string number, Guid assetId, Guid customerId)
    {
        if (Status != "Draft") throw new DomainException("Редактирование запрещено.");
        OrderNumber = number;
        AssetId = assetId;
        CustomerId = customerId;
    }
    
    private void RecalculateTotal()
    {
        TotalAmount = _lines.Sum(x => x.Total);
    }
}