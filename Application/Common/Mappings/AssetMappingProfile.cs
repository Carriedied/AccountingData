using Application.Features.Assets.Commands.CreateAsset;
using Application.Features.Assets.Queries;
using Application.Features.Contacts.Commands.CreateContact;
using Application.Features.Contacts.Queries;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class AssetMappingProfile : Profile
{
    public AssetMappingProfile()
    {
        CreateMap<CreateAssetCommand, Asset>()
            .ConstructUsing((src, ctx) => new Asset(
                Guid.Empty,
                src.Name,
                src.AssetType))
            .AfterMap((src, dest) =>
            {
                if (src.Metadata != null)
                {
                    foreach (var item in src.Metadata)
                        dest.UpdateMetadata(item.Key, item.Value);
                }
            });
        CreateMap<Asset, AssetDto>();
    }
}