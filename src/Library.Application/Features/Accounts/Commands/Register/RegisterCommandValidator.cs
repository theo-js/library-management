using FluentValidation;
using Library.Application.Common.Validation;

namespace Library.Application.Features.Accounts.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(30)
            .Matches(IdentityCharacterRules.Regex)
            .WithMessage("The first name contains characters that are not allowed.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(50)
            .Matches(IdentityCharacterRules.Regex)
            .WithMessage("The last name contains characters that are not allowed.");

        RuleFor(x => x.Email).NotEmpty().EmailAddress();

        RuleFor(x => x.Password).NotEmpty();
    }
}
