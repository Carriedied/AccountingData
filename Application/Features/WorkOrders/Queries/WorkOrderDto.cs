namespace Application.Features.WorkOrders.Queries;

public record WorkOrderDto(
    Guid Id,
    string OrderNumber,
    Guid AssetId,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    List<OrderLineDto> Lines);