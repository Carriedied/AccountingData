using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Finances.Commands.UpdateTransaction;

public class UpdateTransactionCommandHandler : IRequestHandler<UpdateTransactionCommand>
{
    private readonly IApplicationDbContext _context;
    public UpdateTransactionCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (transaction == null) throw new Exception("Транзакция не найдена.");
        
        transaction.SetCategory(request.Category);
        transaction.SetComment(request.Comment);
        
        await _context.SaveChangesAsync(cancellationToken);
    }
}