using Application.Interfaces;
using MediatR;

namespace Application.Features.Assets.Commands.DeleteAsset;

public class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteAssetCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Assets
            .FindAsync(new object[] { request.Id }, cancellationToken);
        
        if (entity == null)
        {
            throw new Exception($"Актив с ID {request.Id} не найден.");
        }
        
        _context.Assets.Remove(entity);
        
        await _context.SaveChangesAsync(cancellationToken);
    }
}