using MediatR;

namespace Application.Features.Finances.Commands.UpdateTransaction;

public record UpdateTransactionCommand(Guid Id, string Category, string? Comment) : IRequest;