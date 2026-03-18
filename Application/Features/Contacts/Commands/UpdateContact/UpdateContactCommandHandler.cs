using Application.Interfaces;
using MediatR;

namespace Application.Features.Contacts.Commands.UpdateContact;

public class UpdateContactCommandHandler : IRequestHandler<UpdateContactCommand>
{
    private readonly IApplicationDbContext _context;
    public UpdateContactCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(UpdateContactCommand request, CancellationToken cancellationToken)
    {
        var contact = await _context.Contacts.FindAsync(new object[] { request.Id }, cancellationToken);
        if (contact == null) throw new Exception("Контакт не найден");

        contact.UpdateInfo(request.Name, request.Phone, request.Email);

        if (request.Metadata != null)
            foreach (var meta in request.Metadata) contact.UpdateMetadata(meta.Key, meta.Value);

        await _context.SaveChangesAsync(cancellationToken);
    }
}