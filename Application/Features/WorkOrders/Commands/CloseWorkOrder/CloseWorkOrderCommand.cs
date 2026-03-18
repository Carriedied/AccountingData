using MediatR;

namespace Application.Features.WorkOrders.Commands.CloseWorkOrder;

public record CloseWorkOrderCommand(Guid Id) : IRequest;