using FluentValidation;

namespace Application.Features.WorkOrders.Commands.UpdateWorkOrder;

public class UpdateWorkOrderCommandValidator : AbstractValidator<UpdateWorkOrderCommand>
{
    public UpdateWorkOrderCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.OrderNumber).NotEmpty().MaximumLength(50);
    }
}