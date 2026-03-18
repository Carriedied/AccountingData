using MediatR;

namespace Application.Features.Contacts.Queries.GetContacts;

public record GetContactsQuery : IRequest<List<ContactDto>>;