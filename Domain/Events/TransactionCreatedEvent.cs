using Domain.Interfaces;

namespace Domain.Events;

public record TransactionCreatedEvent(Guid TransactionId, Guid TenantId, decimal Amount) : IDomainEvent;