using MediatR;

namespace Application.Features.Finances.Queries.GetFinancialSummary;

public record GetFinancialSummaryQuery : IRequest<FinancialSummaryDto>;