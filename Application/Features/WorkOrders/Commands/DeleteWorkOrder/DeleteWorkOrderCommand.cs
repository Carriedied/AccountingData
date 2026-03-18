using MediatR;

namespace Application.Features.WorkOrders.Commands.DeleteWorkOrder;

public record DeleteWorkOrderCommand(Guid Id) : IRequest;