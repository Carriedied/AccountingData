using Domain.Interfaces;

namespace Domain.Events.Orders;

public record OrderStatusChangedEvent(Guid OrderId, string OldStatus, string NewStatus) : IDomainEvent;