using FluentValidation;

namespace Application.Features.Warehouses.Commands.UpdateWarehouse;

public class UpdateWarehouseCommandValidator : AbstractValidator<UpdateWarehouseCommand>
{
    public UpdateWarehouseCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("ID склада обязателен.");
        RuleFor(x => x.NewName)
            .NotEmpty().WithMessage("Новое название не может быть пустым.")
            .MaximumLength(100).WithMessage("Название слишком длинное.");
    }
}