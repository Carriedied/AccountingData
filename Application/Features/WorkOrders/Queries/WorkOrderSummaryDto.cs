namespace Application.Features.WorkOrders.Queries;

public record WorkOrderSummaryDto(
    Guid Id,
    string OrderNumber,
    string AssetName,
    string ContactName,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt);