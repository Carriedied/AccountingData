using MediatR;

namespace Application.Features.Finances.Commands.DeleteTransaction;

public record DeleteTransactionCommand(Guid Id) : IRequest;