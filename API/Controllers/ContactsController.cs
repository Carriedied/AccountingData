using Application.Features.Contacts.Commands.CreateContact;
using Application.Features.Contacts.Commands.DeleteCommand;
using Application.Features.Contacts.Commands.UpdateContact;
using Application.Features.Contacts.Queries;
using Application.Features.Contacts.Queries.GetContactById;
using Application.Features.Contacts.Queries.GetContacts;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class ContactsController : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateContactCommand command) => await Mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<List<ContactDto>>> GetAll() => await Mediator.Send(new GetContactsQuery());

    [HttpGet("{id}")]
    public async Task<ActionResult<ContactDto>> GetById(Guid id) => await Mediator.Send(new GetContactByIdQuery(id));

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, UpdateContactCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteContactCommand(id));
        return NoContent();
    }
}