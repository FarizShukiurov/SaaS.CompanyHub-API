using FluentValidation;
using SaaS.CompanyHub.Entities;
using SaaS.CompanyHub_API.Dtos;

namespace SaaS.CompanyHub_API.Validators;

/// <summary>
/// Validator for the UpdateTaskRequest DTO.
/// Ensures task update data meets validation requirements.
/// </summary>
public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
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

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Status must be a valid value: ToDo, InProgress, or Done.");
    }
}
