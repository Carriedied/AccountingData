using MediatR;

namespace Application.Features.Audit.Queries.GetAuditLogs;

public record GetAuditLogsQuery(Guid? EntityId = null) : IRequest<List<AuditLogDto>>;