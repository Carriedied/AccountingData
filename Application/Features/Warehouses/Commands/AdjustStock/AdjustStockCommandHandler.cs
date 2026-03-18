using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Warehouses.Commands.AdjustStock;

public class AdjustStockCommandHandler : IRequestHandler<AdjustStockCommand>
{
    private readonly IApplicationDbContext _context;

    public AdjustStockCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(AdjustStockCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.WarehouseId, cancellationToken);

        if (warehouse == null) throw new Exception("Склад не найден.");
        
        warehouse.AdjustStock(request.Name, request.SKU, request.Amount, request.Unit);

        await _context.SaveChangesAsync(cancellationToken);
    }
}