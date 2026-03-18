using Application.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Warehouses.Queries.GetWarehouseStock;

public class GetWarehouseStockQueryHandler : IRequestHandler<GetWarehouseStockQuery, WarehouseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetWarehouseStockQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<WarehouseDto> Handle(GetWarehouseStockQuery request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses
            .Include(x => x.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.WarehouseId, cancellationToken);

        if (warehouse == null) throw new Exception("Склад не найден.");

        return _mapper.Map<WarehouseDto>(warehouse);
    }
}