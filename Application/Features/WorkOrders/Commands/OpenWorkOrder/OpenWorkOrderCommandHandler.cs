using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.WorkOrders.Commands.OpenWorkOrder;

public class OpenWorkOrderCommandHandler : IRequestHandler<OpenWorkOrderCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public OpenWorkOrderCommandHandler(IApplicationDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    public async Task<Guid> Handle(OpenWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new WorkOrder(
            _tenantProvider.GetTenantId(),
            request.AssetId,
            request.CustomerId,
            request.OrderNumber);

        _context.WorkOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);
        return order.Id;
    }
}