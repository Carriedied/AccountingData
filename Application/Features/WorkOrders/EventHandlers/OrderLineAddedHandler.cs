using Application.Features.Warehouses.Commands.AdjustStock;
using Application.Interfaces;
using Domain.Events.Orders;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.EventHandlers;

public class OrderLineAddedHandler : INotificationHandler<OrderLineAddedEvent>
{
    private readonly ISender _mediator;
    private readonly IApplicationDbContext _context;

    public OrderLineAddedHandler(ISender mediator, IApplicationDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    public async Task Handle(OrderLineAddedEvent notification, CancellationToken cancellationToken)
    {
        // Нам нужно списывать только ТОВАРЫ (Materials), услуги (Services) не влияют на склад
        // Для этого добавим поле LineType в наше событие OrderLineAddedEvent
        if (notification.LineType != "Material") return;

        // В MVP берем первый попавшийся склад этого клиента (Tenant)
        var warehouse = await _context.Warehouses
            .FirstOrDefaultAsync(x => x.TenantId == notification.TenantId, cancellationToken);

        if (warehouse == null) return;

        // Вызываем команду корректировки склада
        await _mediator.Send(new AdjustStockCommand(
            WarehouseId: warehouse.Id,
            Name: notification.Description,
            SKU: "AUTO-SKU", // В идеале SKU должен приходить из команды AddOrderLine
            Amount: -notification.Qty, // Минус, так как это списание
            Unit: "шт"
        ), cancellationToken);
    }
}