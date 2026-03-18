using FluentValidation;

namespace Application.Features.Assets.Commands.DeleteAsset;

public class DeleteAssetCommandValidator : AbstractValidator<DeleteAssetCommand>
{
    public DeleteAssetCommandValidator()
    {
        RuleFor(v => v.Id).NotEmpty().WithMessage("ID актива обязателен для удаления.");
    }
}