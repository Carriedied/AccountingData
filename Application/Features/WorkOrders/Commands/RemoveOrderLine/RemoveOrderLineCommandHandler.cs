using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.Commands.RemoveOrderLine;

public class RemoveOrderLineCommandHandler : IRequestHandler<RemoveOrderLineCommand>
{
    private readonly IApplicationDbContext _context;
    public RemoveOrderLineCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(RemoveOrderLineCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.WorkOrders
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, cancellationToken);

        if (order == null) throw new Exception("Заказ не найден.");
        
        order.RemoveLine(request.LineId);

        await _context.SaveChangesAsync(cancellationToken);
    }
}