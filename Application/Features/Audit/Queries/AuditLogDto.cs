namespace Application.Features.Audit.Queries;

public record AuditLogDto(
    Guid Id,
    string Action,
    string EntityName,
    Guid EntityId,
    DateTime Timestamp,
    string Details,
    Guid? UserId);