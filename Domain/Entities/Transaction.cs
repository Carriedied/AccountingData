using Domain.Common;
using Domain.Events.Finance;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Transaction : AggregateRoot, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public Guid? ContactId { get; private set; } // Кто платит / Кому платим
    public Guid? OrderId { get; private set; } // Связь с заказом (опционально)
    public Money Amount { get; private set; }
    public string Type { get; private set; } // "Income" (Доход) или "Expense" (Расход)
    public string Category { get; private set; } // Например: "ServicePayment", "StockPurchase"
    public DateTime Timestamp { get; private set; }
    public string Comment { get; private set; }

    // Конструктор для Entity Framework
    private Transaction()
    {
    }

    public Transaction(Guid tenantId, Money amount, string type, string category, Guid? orderId = null)
    {
        if (amount.Amount <= 0)
            throw new DomainException("Сумма транзакции должна быть положительной.");

        if (string.IsNullOrWhiteSpace(type))
            throw new DomainException("Тип транзакции обязателен.");

        TenantId = tenantId;
        Amount = amount;
        Type = type;
        Category = category;
        OrderId = orderId;
        Timestamp = DateTime.UtcNow;
        
        AddDomainEvent(new TransactionRegisteredEvent(Id, TenantId, amount, type));
    }

    // Метод для привязки Контакта (Клиента или Поставщика)
    public void SetContact(Guid contactId)
    {
        if (contactId == Guid.Empty)
            throw new DomainException("ID контакта не может быть пустым.");

        ContactId = contactId;
    }

    // Метод для добавления/изменения комментария
    public void SetComment(string? comment)
    {
        Comment = (comment?.Length > 500 ? comment.Substring(0, 500) : comment) ?? string.Empty;
    }
    
    public void SetCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new DomainException("Категория транзакции не может быть пустой.");
        
        Category = category;
    }
}