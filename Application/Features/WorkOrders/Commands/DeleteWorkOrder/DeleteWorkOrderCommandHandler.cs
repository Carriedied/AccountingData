using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.Commands.DeleteWorkOrder;

public class DeleteWorkOrderCommandHandler : IRequestHandler<DeleteWorkOrderCommand>
{
    private readonly IApplicationDbContext _context;
    public DeleteWorkOrderCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.WorkOrders
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (order == null) throw new Exception("Заказ не найден.");
        
        if (order.Status != "Draft")
            throw new Exception("Нельзя удалить заказ, который уже был запущен в работу или закрыт. Его можно только аннулировать (сменить статус).");

        _context.WorkOrders.Remove(order);
        await _context.SaveChangesAsync(cancellationToken);
    }
}