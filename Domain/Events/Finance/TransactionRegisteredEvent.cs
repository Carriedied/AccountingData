using Domain.Interfaces;
using Domain.ValueObjects;

namespace Domain.Events.Finance;

public record TransactionRegisteredEvent(Guid TransactionId, Guid TenantId, Money Amount, string Type) : IDomainEvent;