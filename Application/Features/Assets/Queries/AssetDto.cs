namespace Application.Features.Assets.Queries;

public record AssetDto(
    Guid Id,
    string Name,
    string AssetType,
    Dictionary<string, object> Data,
    DateTime? ExpiryDate);