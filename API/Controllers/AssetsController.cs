using Application.Features.Assets.Commands.CreateAsset;
using Application.Features.Assets.Commands.DeleteAsset;
using Application.Features.Assets.Commands.UpdateAsset;
using Application.Features.Assets.Queries;
using Application.Features.Assets.Queries.GetAssetById;
using Application.Features.Assets.Queries.GetAssets;
using Application.Features.Assets.Queries.GetExpiringAssets;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class AssetsController : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateAssetCommand command) => await Mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<List<AssetDto>>> GetAll() => await Mediator.Send(new GetAssetsQuery());

    [HttpGet("{id}")]
    public async Task<ActionResult<AssetDto>> GetById(Guid id) => await Mediator.Send(new GetAssetByIdQuery(id));

    [HttpGet("expiring")]
    public async Task<ActionResult<List<AssetDto>>> GetExpiring([FromQuery] int days = 7) 
        => await Mediator.Send(new GetExpiringAssetsQuery(days));

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, UpdateAssetCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteAssetCommand(id));
        return NoContent();
    }
}