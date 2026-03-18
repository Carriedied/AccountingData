using FluentValidation;

namespace Application.Features.Contacts.Commands.UpdateContact;

public class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("ID контакта обязателен.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithMessage("Имя не может быть пустым.");
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Некорректный формат Email.");
    }
}