using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.Commands.UpdateWorkOrder;

public class UpdateWorkOrderCommandHandler : IRequestHandler<UpdateWorkOrderCommand>
{
    private readonly IApplicationDbContext _context;
    public UpdateWorkOrderCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(UpdateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.WorkOrders
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (order == null) throw new Exception("Заказ не найден.");
        
        // Проверка бизнес-логики: нельзя менять реквизиты закрытого заказа
        if (order.Status != "Draft") 
            throw new Exception("Нельзя редактировать заказ, который уже в работе или закрыт.");

        // В Domain сущности WorkOrder нужно добавить метод UpdateBasicInfo
        // или просто обновить поля, если сеттеры позволяют (но лучше через метод)
        // Для MVP обновим напрямую через рефлексию или метод (добавь его в Domain)
        order.UpdateInfo(request.OrderNumber, request.AssetId, request.CustomerId);

        await _context.SaveChangesAsync(cancellationToken);
    }
}