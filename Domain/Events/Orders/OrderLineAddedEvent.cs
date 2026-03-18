using Domain.Interfaces;
using Domain.ValueObjects;

namespace Domain.Events.Orders;

public record OrderLineAddedEvent(
    Guid OrderId, 
    Guid TenantId, 
    string Description, 
    decimal Qty, 
    Money Price, 
    string LineType) : IDomainEvent;