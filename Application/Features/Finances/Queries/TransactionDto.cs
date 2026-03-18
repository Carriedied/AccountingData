namespace Application.Features.Finances.Queries;

public record TransactionDto(
    Guid Id,
    Guid? OrderId,
    Guid? ContactId,
    decimal Amount,
    string Currency,
    string Type,
    string Category,
    DateTime Timestamp,
    string Comment);