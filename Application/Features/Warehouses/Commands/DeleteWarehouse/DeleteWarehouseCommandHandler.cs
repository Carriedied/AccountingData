using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Warehouses.Commands.DeleteWarehouse;

public class DeleteWarehouseCommandHandler : IRequestHandler<DeleteWarehouseCommand>
{
    private readonly IApplicationDbContext _context;
    public DeleteWarehouseCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses.Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (warehouse == null) throw new Exception("Склад не найден.");
        
        if (warehouse.Items.Any(x => x.Quantity != 0))
            throw new Exception("Нельзя удалить склад, на котором есть товары. Сначала спишите остатки.");

        _context.Warehouses.Remove(warehouse);
        await _context.SaveChangesAsync(cancellationToken);
    }
}