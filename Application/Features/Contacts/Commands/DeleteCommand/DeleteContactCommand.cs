using MediatR;

namespace Application.Features.Contacts.Commands.DeleteCommand;

public record DeleteContactCommand(Guid Id) : IRequest;