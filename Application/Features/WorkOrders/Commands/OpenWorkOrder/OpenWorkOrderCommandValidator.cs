using FluentValidation;

namespace Application.Features.WorkOrders.Commands.OpenWorkOrder;

public class OpenWorkOrderCommandValidator : AbstractValidator<OpenWorkOrderCommand>
{
    public OpenWorkOrderCommandValidator()
    {
        RuleFor(x => x.AssetId).NotEmpty();
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.OrderNumber).NotEmpty().MaximumLength(50);
    }
}