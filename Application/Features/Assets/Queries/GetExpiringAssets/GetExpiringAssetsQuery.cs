using MediatR;

namespace Application.Features.Assets.Queries.GetExpiringAssets;

public record GetExpiringAssetsQuery(int DaysAhead = 7) : IRequest<List<AssetDto>>;