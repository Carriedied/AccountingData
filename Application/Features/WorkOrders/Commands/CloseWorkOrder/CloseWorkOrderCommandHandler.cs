using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.Commands.CloseWorkOrder;

public class CloseWorkOrderCommandHandler : IRequestHandler<CloseWorkOrderCommand>
{
    private readonly IApplicationDbContext _context;
    public CloseWorkOrderCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(CloseWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.WorkOrders
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (order == null) throw new Exception("Заказ не найден.");
        
        order.CloseOrder();

        await _context.SaveChangesAsync(cancellationToken);
    }
}