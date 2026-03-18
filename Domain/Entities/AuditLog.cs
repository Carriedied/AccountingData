using Domain.Common;
using Domain.Events;
using Domain.Interfaces;

namespace Domain.Entities;

public class AuditLog : AggregateRoot, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public Guid? UserId { get; private set; } // Кто сделал (если авторизован)
    public string Action { get; private set; } // Название события (OrderClosed)
    public string EntityName { get; private set; } // К чему относится (WorkOrder)
    public Guid EntityId { get; private set; } // ID объекта
    public string Details { get; private set; } // JSON с деталями (что именно изменилось)
    public DateTime Timestamp { get; private set; }

    private AuditLog()
    {
    }

    public AuditLog(Guid tenantId, Guid? userId, string action, string entityName, Guid entityId, string details)
    {
        TenantId = tenantId;
        UserId = userId;
        Action = action;
        EntityName = entityName;
        EntityId = entityId;
        Details = details;
        Timestamp = DateTime.UtcNow;
        
        AddDomainEvent(new AuditLogCreatedEvent(Id, TenantId));
    }
}