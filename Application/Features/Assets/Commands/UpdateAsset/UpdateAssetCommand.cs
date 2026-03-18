using MediatR;

namespace Application.Features.Assets.Commands.UpdateAsset;

public record UpdateAssetCommand(
    Guid Id, 
    string Name, 
    Dictionary<string, object>? Metadata = null,
    DateTime? ExpiryDate = null) : IRequest;