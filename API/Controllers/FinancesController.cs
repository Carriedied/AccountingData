using Application.Features.Finances.Commands.CreateTransaction;
using Application.Features.Finances.Commands.DeleteTransaction;
using Application.Features.Finances.Queries;
using Application.Features.Finances.Queries.GetFinancialSummary;
using Application.Features.Finances.Queries.GetTransactions;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class FinancesController : BaseApiController
{
    [HttpGet("summary")]
    public async Task<ActionResult<FinancialSummaryDto>> GetSummary() => await Mediator.Send(new GetFinancialSummaryQuery());

    [HttpGet("transactions")]
    public async Task<ActionResult<List<TransactionDto>>> GetTransactions([FromQuery] Guid? orderId) 
        => await Mediator.Send(new GetTransactionsQuery(OrderId: orderId));

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateTransactionCommand command) => await Mediator.Send(command);

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteTransactionCommand(id));
        return NoContent();
    }
}