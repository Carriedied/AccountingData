using Application.Interfaces;
using Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.Commands.UpdateOrderLine;

public class UpdateOrderLineCommandHandler : IRequestHandler<UpdateOrderLineCommand>
{
    private readonly IApplicationDbContext _context;
    public UpdateOrderLineCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(UpdateOrderLineCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.WorkOrders
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, cancellationToken);

        if (order == null) throw new Exception("Заказ не найден.");

        // В Domain (WorkOrder.cs) нам нужен метод для обновления строки
        order.UpdateLine(request.LineId, request.NewQty, new Money(request.NewPrice));

        await _context.SaveChangesAsync(cancellationToken);
    }
}