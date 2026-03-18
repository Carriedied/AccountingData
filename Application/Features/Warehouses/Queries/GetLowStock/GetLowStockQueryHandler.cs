using Application.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Warehouses.Queries.GetLowStock;

public class GetLowStockQueryHandler : IRequestHandler<GetLowStockQuery, List<InventoryItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetLowStockQueryHandler(IApplicationDbContext context, IMapper mapper) 
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<InventoryItemDto>> Handle(GetLowStockQuery request, CancellationToken cancellationToken)
    {
        var lowStockItems = await _context.Warehouses
            .SelectMany(w => w.Items)
            .Where(i => i.Quantity <= 5)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<InventoryItemDto>>(lowStockItems);
    }
}