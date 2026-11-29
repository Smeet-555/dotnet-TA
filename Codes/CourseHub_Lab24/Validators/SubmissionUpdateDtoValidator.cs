using CourseHub.Lab24.DTOs.Submissions;
using FluentValidation;

namespace CourseHub.Lab24.Validators
{
    public class SubmissionUpdateDtoValidator : AbstractValidator<SubmissionUpdateDto>
    {
        public SubmissionUpdateDtoValidator()
        {
            RuleFor(x => x.FilePath)
                .NotEmpty()
                .MaximumLength(500)
                .WithMessage("FilePath must not be empty and must not exceed 500 characters.");

            RuleFor(x => x.MarksObtained)
                .Must((request, marks, context) =>
                {
                    if (!marks.HasValue)
                    {
                        return true;
                    }

                    if (!context.RootContextData.TryGetValue(
                            "AssignmentMaxMarks",
                            out var value))
                    {
                        return false;
                    }

                    int maxMarks = Convert.ToInt32(value);

                    return marks.Value <= maxMarks;
                })
                .WithMessage("Marks obtained cannot exceed the assignment's maximum marks.");

            RuleFor(x => x.Status)
                .NotEmpty()
                .WithMessage("Status is required.");

            RuleFor(x => x.SubmittedAt)
                .NotEmpty()
                .WithMessage("SubmittedAt is required.");
        }
    }
}
