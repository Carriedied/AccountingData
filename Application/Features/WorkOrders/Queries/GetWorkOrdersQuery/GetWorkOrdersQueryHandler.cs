using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.WorkOrders.Queries.GetWorkOrdersQuery;

public class GetWorkOrdersQueryHandler : IRequestHandler<GetWorkOrdersQuery, List<WorkOrderSummaryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetWorkOrdersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<WorkOrderSummaryDto>> Handle(GetWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.WorkOrders
            .AsNoTracking()
            .Select(o => new WorkOrderSummaryDto(
                o.Id,
                o.OrderNumber,
                _context.Assets.Where(a => a.Id == o.AssetId).Select(a => a.Name).FirstOrDefault() ?? "Удалено",
                _context.Contacts.Where(c => c.Id == o.CustomerId).Select(c => c.Name).FirstOrDefault() ?? "Удалено",
                o.Status,
                o.TotalAmount,
                EF.Property<DateTime>(o, "CreatedAt")
            ))
            .OrderByDescending(x => x.OrderNumber)
            .ToListAsync(cancellationToken);

        return orders;
    }
}