using Application.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Audit.Queries.GetAuditLogs;

public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, List<AuditLogDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAuditLogsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.AuditLogs.AsNoTracking();

        // Если указан ID объекта (например, конкретной машины), фильтруем по нему
        if (request.EntityId.HasValue)
        {
            query = query.Where(x => x.EntityId == request.EntityId);
        }

        var logs = await query
            .OrderByDescending(x => x.Timestamp) // Сначала свежие
            .Take(100) // Ограничиваем MVP выборку для скорости
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<AuditLogDto>>(logs);
    }
}