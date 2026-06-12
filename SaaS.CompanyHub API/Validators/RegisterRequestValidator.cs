using FluentValidation;
using SaaS.CompanyHub_API.Dtos;

namespace SaaS.CompanyHub_API.Validators;

/// <summary>
/// Validator for the RegisterRequest DTO.
/// Ensures registration data meets security and business requirements.
/// </summary>
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.CompanyName)
            .NotEmpty()
            .WithMessage("Company name is required.")
            .MinimumLength(2)
            .WithMessage("Company name must be at least 2 characters long.")
            .MaximumLength(100)
            .WithMessage("Company name must not exceed 100 characters.");

        RuleFor(x => x.AdminEmail)
            .NotEmpty()
            .WithMessage("Admin email is required.")
            .EmailAddress()
            .WithMessage("Admin email must be a valid email address.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required.")
            .MaximumLength(100)
            .WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required.")
            .MaximumLength(100)
            .WithMessage("Last name must not exceed 100 characters.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long.")
            .Matches(@"[A-Z]")
            .WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]")
            .WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"[0-9]")
            .WithMessage("Password must contain at least one number.");
    }
}
