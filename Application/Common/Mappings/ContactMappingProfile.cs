using Application.Features.Contacts.Commands.CreateContact;
using Application.Features.Contacts.Queries;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class ContactMappingProfile : Profile
{
    public ContactMappingProfile()
    {
        CreateMap<CreateContactCommand, Contact>()
            .ConstructUsing(src => new Contact(
                Guid.Empty,
                src.Name,
                src.Type,
                src.Phone ?? string.Empty,
                src.Email ?? string.Empty))
            .AfterMap((src, dest) =>
            {
                if (src.Metadata != null)
                {
                    foreach (var meta in src.Metadata)
                        dest.UpdateMetadata(meta.Key, meta.Value);
                }
            });

        CreateMap<Contact, ContactDto>();
    }
}