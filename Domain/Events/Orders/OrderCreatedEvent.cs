using Domain.Interfaces;

namespace Domain.Events.Orders;

public record OrderCreatedEvent(Guid OrderId, Guid TenantId, string OrderNumber) : IDomainEvent;