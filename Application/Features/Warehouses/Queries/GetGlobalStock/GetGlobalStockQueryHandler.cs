using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Warehouses.Queries.GetGlobalStock;

public class GetGlobalStockQueryHandler : IRequestHandler<GetGlobalStockQuery, List<GlobalStockDto>>
{
    private readonly IApplicationDbContext _context;
    public GetGlobalStockQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<GlobalStockDto>> Handle(GetGlobalStockQuery request, CancellationToken cancellationToken)
    {
        return await _context.Warehouses
            .SelectMany(w => w.Items)
            .GroupBy(i => new { i.SKU, i.Name, i.Unit })
            .Select(g => new GlobalStockDto(
                g.Key.SKU,
                g.Key.Name,
                g.Sum(x => x.Quantity),
                g.Key.Unit
            ))
            .ToListAsync(cancellationToken);
    }
}