using FluentValidation;

namespace Application.Features.Contacts.Commands.CreateContact;

public class CreateContactCommandValidator : AbstractValidator<CreateContactCommand>
{
    public CreateContactCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Type).Must(x => x == "Customer" || x == "Supplier")
            .WithMessage("Тип должен быть Customer или Supplier");
    }
}