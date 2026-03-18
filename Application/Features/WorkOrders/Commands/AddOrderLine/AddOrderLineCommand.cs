using MediatR;

namespace Application.Features.WorkOrders.Commands.AddOrderLine;

public record AddOrderLineCommand(
    Guid OrderId, 
    string Description, 
    decimal Qty, 
    decimal Price, 
    string Type) : IRequest;