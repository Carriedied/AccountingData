using MediatR;

namespace Application.Features.Assets.Queries.GetAssets;

public record GetAssetsQuery() : IRequest<List<AssetDto>>;