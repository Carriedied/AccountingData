using Application.Interfaces;
using Domain.Entities;
using Domain.Events.Orders;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.WorkOrders.EventHandlers;

public class OrderClosedHandler : INotificationHandler<OrderClosedEvent>
{
    private readonly IApplicationDbContext _context;

    public OrderClosedHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(OrderClosedEvent notification, CancellationToken cancellationToken)
    {
        // Создаем финансовую транзакцию на полную сумму заказа
        var transaction = new Transaction(
            notification.TenantId,
            new Money(notification.TotalAmount),
            "Income",         // Тип: Доход
            "OrderPayment",   // Категория: Оплата заказа
            notification.OrderId);

        transaction.SetComment($"Автоматическое начисление по заказу №{notification.OrderId}");

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);
    }
}