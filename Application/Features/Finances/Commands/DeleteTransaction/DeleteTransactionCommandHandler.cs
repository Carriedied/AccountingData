using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Finances.Commands.DeleteTransaction;

public class DeleteTransactionCommandHandler : IRequestHandler<DeleteTransactionCommand>
{
    private readonly IApplicationDbContext _context;
    public DeleteTransactionCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (transaction == null) throw new Exception("Транзакция не найдена.");

        // БИЗНЕС-ПРАВИЛО: Нельзя удалять старые транзакции (например, старше 24 часов)
        if (transaction.Timestamp < DateTime.UtcNow.AddDays(-1))
            throw new Exception("Нельзя удалить транзакцию старше 24 часов. Используйте корректирующий платеж.");

        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync(cancellationToken);
    }
}