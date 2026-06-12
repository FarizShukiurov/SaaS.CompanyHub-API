using FluentValidation;
using SaaS.CompanyHub_API.Dtos;

namespace SaaS.CompanyHub_API.Validators;

/// <summary>
/// Validator for the CreateCommentRequest DTO.
/// Ensures comment creation data meets validation requirements.
/// </summary>
public class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .WithMessage("Comment text is required.")
            .MaximumLength(500)
            .WithMessage("Comment text must not exceed 500 characters.");
    }
}
