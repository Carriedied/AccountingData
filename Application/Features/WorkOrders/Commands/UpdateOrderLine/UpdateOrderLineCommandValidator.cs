using FluentValidation;

namespace Application.Features.WorkOrders.Commands.UpdateOrderLine;

public class UpdateOrderLineCommandValidator : AbstractValidator<UpdateOrderLineCommand>
{
    public UpdateOrderLineCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.LineId).NotEmpty();
        RuleFor(x => x.NewQty).GreaterThan(0).WithMessage("Количество должно быть больше 0");
        RuleFor(x => x.NewPrice).GreaterThanOrEqualTo(0).WithMessage("Цена не может быть отрицательной");
    }
}