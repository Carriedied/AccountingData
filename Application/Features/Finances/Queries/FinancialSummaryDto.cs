namespace Application.Features.Finances.Queries;

public record FinancialSummaryDto(decimal TotalIncome, decimal TotalExpense, decimal NetProfit);