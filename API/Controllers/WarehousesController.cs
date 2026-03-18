using Application.Features.Warehouses.Commands.AdjustStock;
using Application.Features.Warehouses.Commands.CreateWarehouse;
using Application.Features.Warehouses.Queries;
using Application.Features.Warehouses.Queries.GetGlobalStock;
using Application.Features.Warehouses.Queries.GetLowStock;
using Application.Features.Warehouses.Queries.GetWarehouseStock;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class WarehousesController : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateWarehouseCommand command) => await Mediator.Send(command);

    [HttpPost("adjust")]
    public async Task<ActionResult> AdjustStock(AdjustStockCommand command)
    {
        await Mediator.Send(command);
        return Ok();
    }

    [HttpGet("{id}/stock")]
    public async Task<ActionResult<WarehouseDto>> GetStock(Guid id) => await Mediator.Send(new GetWarehouseStockQuery(id));

    [HttpGet("global-stock")]
    public async Task<ActionResult<List<GlobalStockDto>>> GetGlobalStock() => await Mediator.Send(new GetGlobalStockQuery());

    [HttpGet("low-stock")]
    public async Task<ActionResult<List<InventoryItemDto>>> GetLowStock() => await Mediator.Send(new GetLowStockQuery());
}