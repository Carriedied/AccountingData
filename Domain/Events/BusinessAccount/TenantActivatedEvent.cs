using Domain.Interfaces;

namespace Domain.Events.BusinessAccount;

public record TenantActivatedEvent(Guid TenantId) : IDomainEvent;