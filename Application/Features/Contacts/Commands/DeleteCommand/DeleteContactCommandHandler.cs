using Application.Interfaces;
using MediatR;

namespace Application.Features.Contacts.Commands.DeleteCommand;

public class DeleteContactCommandHandler : IRequestHandler<DeleteContactCommand>
{
    private readonly IApplicationDbContext _context;
    public DeleteContactCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteContactCommand request, CancellationToken cancellationToken)
    {
        var contact = await _context.Contacts.FindAsync(new object[] { request.Id }, cancellationToken);
        if (contact == null) throw new Exception("Контакт не найден");

        _context.Contacts.Remove(contact);
        await _context.SaveChangesAsync(cancellationToken);
    }
}