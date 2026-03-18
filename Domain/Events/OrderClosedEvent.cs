using Domain.Interfaces;

namespace Domain.Events;

public record OrderClosedEvent(Guid OrderId, Guid TenantId, decimal FinalAmount) : IDomainEvent;