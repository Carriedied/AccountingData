using FluentValidation;

namespace Application.Features.Finances.Commands.CreateTransaction;

public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Сумма должна быть больше нуля.");
        RuleFor(x => x.Type).Must(x => x == "Income" || x == "Expense");
        RuleFor(x => x.Category).NotEmpty();
    }
}