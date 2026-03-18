using MediatR;

namespace Application.Features.WorkOrders.Queries.GetWorkOrderById;

public record GetWorkOrderByIdQuery(Guid Id) : IRequest<WorkOrderDto>;