using CourseHub.Lab19.DTOs.Submissions;
using FluentValidation;

namespace CourseHub.Lab19.Validators
{
    public class SubmissionCreateDtoValidator : AbstractValidator<SubmissionCreateDto>
    {
        public SubmissionCreateDtoValidator()
        {
            RuleFor(x => x.AssignmentId)
                .GreaterThan(0)
                .WithMessage("AssignmentId must be greater than zero.");

            RuleFor(x => x.StudentId)
                .GreaterThan(0)
                .WithMessage("StudentId must be greater than zero.");

            RuleFor(x => x.FilePath)
                .NotEmpty()
                .MaximumLength(500)
                .WithMessage("FilePath must not be empty and must not exceed 500 characters.");

            RuleFor(x => x.SubmittedAt)
                .NotEmpty()
                .WithMessage("SubmittedAt is required.");
        }
    }
}
