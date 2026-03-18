using System.Text.Json;
using Application.Interfaces;
using Domain.Entities;
using Domain.Events;
using Domain.Interfaces;
using MediatR;

namespace Application.Common.EventHandlers;

public class AuditLogHandler : INotificationHandler<IDomainEvent>
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public AuditLogHandler(IApplicationDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    public async Task Handle(IDomainEvent notification, CancellationToken cancellationToken)
    {
        // Не логируем само создание лога (избегаем рекурсии)
        if (notification is AuditLogCreatedEvent) return;

        var tenantId = _tenantProvider.GetTenantId();
        
        // Сериализуем данные события в JSON, чтобы владелец видел подробности
        var details = JsonSerializer.Serialize((object)notification);

        var log = new AuditLog(
            tenantId,
            null, // В будущем достанем из CurrentUserService
            notification.GetType().Name,
            notification.GetType().Name.Replace("Event", ""), 
            Guid.Empty, // Здесь можно вытащить ID через рефлексию, если нужно
            details
        );

        _context.AuditLogs.Add(log);
        // Используем обычный SaveChanges, так как это фоновая задача события
        await _context.SaveChangesAsync(cancellationToken);
    }
}