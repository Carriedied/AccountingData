using MediatR;

namespace Application.Features.WorkOrders.Commands.RemoveOrderLine;

public record RemoveOrderLineCommand(Guid OrderId, Guid LineId) : IRequest;