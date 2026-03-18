using FluentValidation;

namespace Application.Features.Warehouses.Commands.AdjustStock;

public class AdjustStockCommandValidator : AbstractValidator<AdjustStockCommand>
{
    public AdjustStockCommandValidator()
    {
        RuleFor(x => x.SKU).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Amount).NotEqual(0).WithMessage("Сумма корректировки не может быть нулем.");
    }
}