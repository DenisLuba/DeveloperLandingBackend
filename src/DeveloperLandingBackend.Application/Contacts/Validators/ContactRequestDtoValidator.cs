using DeveloperLandingBackend.Application.Contacts.Dtos;
using FluentValidation;

namespace DeveloperLandingBackend.Application.Contacts.Validators;

public sealed class ContactRequestDtoValidator : AbstractValidator<ContactRequestDto>
{
    private const string PhonePattern = @"^\+?[0-9][0-9\s().-]{6,24}$";

    public ContactRequestDtoValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .Length(2, 100);

        RuleFor(request => request.Phone)
            .NotEmpty()
            .Matches(PhonePattern)
            .WithMessage("Phone must be a valid phone number.");

        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(request => request.Comment)
            .NotEmpty()
            .Length(10, 2000);
    }
}
