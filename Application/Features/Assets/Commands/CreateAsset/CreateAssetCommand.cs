using MediatR;

namespace Application.Features.Assets.Commands.CreateAsset;

public record CreateAssetCommand(
    string Name,
    string AssetType,
    Dictionary<string, object>? Metadata = null) : IRequest<Guid>;