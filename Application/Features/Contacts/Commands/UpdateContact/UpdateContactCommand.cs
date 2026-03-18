using MediatR;

namespace Application.Features.Contacts.Commands.UpdateContact;

public record UpdateContactCommand(
    Guid Id, 
    string Name, 
    string? Phone, 
    string? Email,
    Dictionary<string, object>? Metadata) : IRequest;