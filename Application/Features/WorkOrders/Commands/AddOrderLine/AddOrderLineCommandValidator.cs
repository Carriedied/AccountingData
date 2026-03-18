using FluentValidation;

namespace Application.Features.WorkOrders.Commands.AddOrderLine;

public class AddOrderLineCommandValidator : AbstractValidator<AddOrderLineCommand>
{
    public AddOrderLineCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty()
            .WithMessage("Не указан ID заказа.");

        RuleFor(x => x.Description).NotEmpty().MaximumLength(500)
            .WithMessage("Описание работы или товара обязательно.");

        RuleFor(x => x.Qty).GreaterThan(0)
            .WithMessage("Количество должно быть больше нуля.");

        RuleFor(x => x.Price).GreaterThanOrEqualTo(0)
            .WithMessage("Цена не может быть отрицательной.");

        // Проверяем тип (чтобы не было "мусора" в базе)
        RuleFor(x => x.Type).Must(x => x == "Service" || x == "Material")
            .WithMessage("Тип строки должен быть Service (Работа) или Material (Товар).");
    }
}