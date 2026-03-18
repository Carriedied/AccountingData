using MediatR;

namespace Application.Features.Finances.Commands.CreateTransaction;

public record CreateTransactionCommand(
    decimal Amount,
    string Type, 
    string Category,
    Guid? OrderId = null,
    Guid? ContactId = null,
    string? Comment = null) : IRequest<Guid>;