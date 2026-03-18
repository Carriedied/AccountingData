using Domain.Interfaces;

namespace Domain.Events;

public record AuditLogCreatedEvent(Guid LogId, Guid TenantId) : IDomainEvent;