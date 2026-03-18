using Application.Interfaces;
using Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.Commands.AddOrderLine;

public class AddOrderLineCommandHandler : IRequestHandler<AddOrderLineCommand>
{
    private readonly IApplicationDbContext _context;
    public AddOrderLineCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(AddOrderLineCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.WorkOrders
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, cancellationToken);

        if (order == null) throw new Exception("Заказ не найден.");
        
        order.AddLine(request.Description, request.Qty, new Money(request.Price), request.Type);

        await _context.SaveChangesAsync(cancellationToken);
    }
}