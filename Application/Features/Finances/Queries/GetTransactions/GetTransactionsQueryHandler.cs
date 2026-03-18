using Application.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Finances.Queries.GetTransactions;

public class GetTransactionsQueryHandler : IRequestHandler<GetTransactionsQuery, List<TransactionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetTransactionsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Transactions.AsNoTracking();

        if (request.OrderId.HasValue) query = query.Where(x => x.OrderId == request.OrderId);
        if (request.ContactId.HasValue) query = query.Where(x => x.ContactId == request.ContactId);

        var list = await query.OrderByDescending(x => x.Timestamp).ToListAsync(cancellationToken);
        return _mapper.Map<List<TransactionDto>>(list);
    }
}