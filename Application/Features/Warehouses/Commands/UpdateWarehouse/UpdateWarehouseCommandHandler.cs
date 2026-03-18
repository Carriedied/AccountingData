using Application.Interfaces;
using MediatR;

namespace Application.Features.Warehouses.Commands.UpdateWarehouse;

public class UpdateWarehouseCommandHandler : IRequestHandler<UpdateWarehouseCommand>
{
    private readonly IApplicationDbContext _context;
    public UpdateWarehouseCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses.FindAsync(new object[] { request.Id }, cancellationToken);
        if (warehouse == null) throw new Exception("Склад не найден.");
        
        warehouse.Rename(request.NewName);
        await _context.SaveChangesAsync(cancellationToken);
    }
}