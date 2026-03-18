using FluentValidation;

namespace Application.Features.Finances.Commands.DeleteTransaction;

public class DeleteTransactionCommandValidator : AbstractValidator<DeleteTransactionCommand>
{
    public DeleteTransactionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Укажите ID транзакции для удаления.");
    }
}