using Application.Features.Audit.Queries;
using Application.Features.Audit.Queries.GetAuditLogs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class AuditController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<List<AuditLogDto>>> GetLogs([FromQuery] Guid? entityId) 
        => await Mediator.Send(new GetAuditLogsQuery(entityId));
}