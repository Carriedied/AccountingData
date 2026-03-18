using MediatR;

namespace Application.Features.WorkOrders.Queries.GetWorkOrdersQuery;

public record GetWorkOrdersQuery : IRequest<List<WorkOrderSummaryDto>>;