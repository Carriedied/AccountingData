using Application.Features.WorkOrders.Commands.AddOrderLine;
using Application.Features.WorkOrders.Commands.CloseWorkOrder;
using Application.Features.WorkOrders.Commands.OpenWorkOrder;
using Application.Features.WorkOrders.Queries;
using Application.Features.WorkOrders.Queries.GetWorkOrdersQuery;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class WorkOrdersController : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Open(OpenWorkOrderCommand command) => await Mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<List<WorkOrderSummaryDto>>> GetList() => await Mediator.Send(new GetWorkOrdersQuery());

    [HttpPost("lines")]
    public async Task<ActionResult> AddLine(AddOrderLineCommand command)
    {
        await Mediator.Send(command);
        return Ok();
    }

    [HttpPost("{id}/close")]
    public async Task<ActionResult> Close(Guid id)
    {
        await Mediator.Send(new CloseWorkOrderCommand(id));
        return Ok();
    }
}