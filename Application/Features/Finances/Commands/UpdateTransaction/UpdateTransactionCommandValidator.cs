using FluentValidation;

namespace Application.Features.Finances.Commands.UpdateTransaction;

public class UpdateTransactionCommandValidator : AbstractValidator<UpdateTransactionCommand>
{
    public UpdateTransactionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("ID транзакции обязателен.");
        RuleFor(x => x.Category).NotEmpty().WithMessage("Категория не может быть пустой.");
        RuleFor(x => x.Comment).MaximumLength(500).WithMessage("Комментарий слишком длинный.");
    }
}