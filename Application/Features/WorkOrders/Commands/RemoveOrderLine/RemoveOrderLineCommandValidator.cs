using FluentValidation;

namespace Application.Features.WorkOrders.Commands.RemoveOrderLine;

public class RemoveOrderLineCommandValidator : AbstractValidator<RemoveOrderLineCommand>
{
    public RemoveOrderLineCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.LineId).NotEmpty();
    }
}