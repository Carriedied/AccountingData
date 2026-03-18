namespace Application.Features.WorkOrders.Queries;

public record OrderLineDto(
    string Description,
    decimal Quantity,
    decimal PriceAmount,
    string PriceCurrency,
    decimal Total);