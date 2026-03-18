using MediatR;

namespace Application.Features.WorkOrders.Commands.UpdateWorkOrder;

public record UpdateWorkOrderCommand(Guid Id, string OrderNumber, Guid AssetId, Guid CustomerId) : IRequest;