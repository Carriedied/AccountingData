using MediatR;

namespace Application.Features.Contacts.Commands.CreateContact;

public record CreateContactCommand(
    string Name, 
    string Type, 
    string? Phone = null, 
    string? Email = null,
    Dictionary<string, object>? Metadata = null) : IRequest<Guid>;