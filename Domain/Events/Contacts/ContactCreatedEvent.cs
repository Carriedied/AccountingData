using Domain.Interfaces;

namespace Domain.Events.Contacts;

public record ContactCreatedEvent(Guid ContactId, Guid TenantId, string Name) : IDomainEvent;