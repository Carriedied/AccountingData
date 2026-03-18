using MediatR;

namespace Application.Features.WorkOrders.Commands.UpdateOrderLine;

public record UpdateOrderLineCommand(
    Guid OrderId, 
    Guid LineId, 
    decimal NewQty, 
    decimal NewPrice) : IRequest;