using MediatR;

namespace Application.Features.WorkOrders.Commands.OpenWorkOrder;

public record OpenWorkOrderCommand(Guid AssetId, Guid CustomerId, string OrderNumber) : IRequest<Guid>;