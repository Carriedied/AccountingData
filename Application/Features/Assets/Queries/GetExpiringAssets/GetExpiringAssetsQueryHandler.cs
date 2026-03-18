using Application.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Assets.Queries.GetExpiringAssets;

public class GetExpiringAssetsQueryHandler : IRequestHandler<GetExpiringAssetsQuery, List<AssetDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetExpiringAssetsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<AssetDto>> Handle(GetExpiringAssetsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var thresholdDate = today.AddDays(request.DaysAhead);
        
        var expiringAssets = await _context.Assets
            .AsNoTracking()
            .Where(x => x.ExpiryDate != null && 
                        x.ExpiryDate.Value.Date >= today && 
                        x.ExpiryDate.Value.Date <= thresholdDate)
            .OrderBy(x => x.ExpiryDate)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<AssetDto>>(expiringAssets);
    }
}