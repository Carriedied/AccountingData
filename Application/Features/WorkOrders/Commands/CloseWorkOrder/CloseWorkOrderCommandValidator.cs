using FluentValidation;

namespace Application.Features.WorkOrders.Commands.CloseWorkOrder;

public class CloseWorkOrderCommandValidator : AbstractValidator<CloseWorkOrderCommand>
{
    public CloseWorkOrderCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("ID заказа обязателен.");
    }
}