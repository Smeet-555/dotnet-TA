using CourseHub.Lab24.DTOs.Assignments;
using FluentValidation;

namespace CourseHub.Lab24.Validators
{
    public class BulkAssignmentRequestDtoValidator : AbstractValidator<BulkAssignmentRequestDto>
    {
        public BulkAssignmentRequestDtoValidator()
        {
            RuleFor(x => x.Assignments)
                .NotNull()
                .NotEmpty()
                .WithMessage("At least one assignment is required.");

            RuleForEach(x => x.Assignments)
                .ChildRules(item =>
                {
                    item.RuleFor(x => x.Title)
                        .NotEmpty()
                        .MinimumLength(2)
                        .MaximumLength(200)
                        .WithMessage("Each assignment must have a valid title.");

                    item.RuleFor(x => x.MaxMarks)
                        .GreaterThan(0)
                        .WithMessage("MaxMarks must be greater than zero.");
                });
        }
    }
}
