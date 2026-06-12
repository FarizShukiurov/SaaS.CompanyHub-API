using FluentValidation;
using SaaS.CompanyHub_API.Dtos;

namespace SaaS.CompanyHub_API.Validators;

/// <summary>
/// Validator for the LoginRequest DTO.
/// Ensures login credentials meet basic validation requirements.
/// </summary>
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be a valid email address.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}
