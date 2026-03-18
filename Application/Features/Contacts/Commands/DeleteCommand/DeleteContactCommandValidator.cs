using FluentValidation;

namespace Application.Features.Contacts.Commands.DeleteCommand;

public class DeleteContactCommandValidator : AbstractValidator<DeleteContactCommand>
{
    public DeleteContactCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Необходимо указать ID для удаления.");
    }
}