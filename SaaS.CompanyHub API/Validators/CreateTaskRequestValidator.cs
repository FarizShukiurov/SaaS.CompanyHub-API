using FluentValidation;
using SaaS.CompanyHub_API.Dtos;

namespace SaaS.CompanyHub_API.Validators;

/// <summary>
/// Validator for the CreateTaskRequest DTO.
/// Ensures task creation data meets validation requirements.
/// </summary>
public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Task title is required.")
            .MaximumLength(256)
            .WithMessage("Task title must not exceed 256 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Task description is required.")
            .MaximumLength(2000)
            .WithMessage("Task description must not exceed 2000 characters.");
    }
}
