using Domain.Interfaces;

namespace Domain.Events.Orders;

public record OrderClosedEvent(Guid OrderId, Guid TenantId, decimal TotalAmount) : IDomainEvent;