using Application.Interfaces;
using MediatR;

namespace Application.Features.Assets.Commands.UpdateAsset;

public class UpdateAssetCommandHandler : IRequestHandler<UpdateAssetCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateAssetCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(UpdateAssetCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Assets.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null) throw new Exception("Актив не найден");

        entity.Rename(request.Name);
        entity.SetExpiryDate(request.ExpiryDate);

        if (request.Metadata != null)
        {
            foreach (var meta in request.Metadata)
                entity.UpdateMetadata(meta.Key, meta.Value);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}