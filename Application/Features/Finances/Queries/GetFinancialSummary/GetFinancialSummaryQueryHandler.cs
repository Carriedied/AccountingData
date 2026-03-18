using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Finances.Queries.GetFinancialSummary;

public class GetFinancialSummaryQueryHandler : IRequestHandler<GetFinancialSummaryQuery, FinancialSummaryDto>
{
    private readonly IApplicationDbContext _context;
    public GetFinancialSummaryQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FinancialSummaryDto> Handle(GetFinancialSummaryQuery request, CancellationToken cancellationToken)
    {
        var totals = await _context.Transactions
            .AsNoTracking()
            .GroupBy(x => x.Type)
            .Select(g => new { Type = g.Key, Sum = g.Sum(t => t.Amount.Amount) })
            .ToListAsync(cancellationToken);

        var income = totals.FirstOrDefault(x => x.Type == "Income")?.Sum ?? 0;
        var expense = totals.FirstOrDefault(x => x.Type == "Expense")?.Sum ?? 0;

        return new FinancialSummaryDto(income, expense, income - expense);
    }
}