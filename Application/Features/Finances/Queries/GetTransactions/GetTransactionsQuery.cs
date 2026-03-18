using MediatR;

namespace Application.Features.Finances.Queries.GetTransactions;

public record GetTransactionsQuery(Guid? OrderId = null, Guid? ContactId = null) : IRequest<List<TransactionDto>>;