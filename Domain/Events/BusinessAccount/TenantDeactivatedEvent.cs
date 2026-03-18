using Domain.Interfaces;

namespace Domain.Events.BusinessAccount;

public record TenantDeactivatedEvent(Guid TenantId) : IDomainEvent;