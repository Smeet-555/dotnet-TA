using CourseHub.Lab19.DTOs.Assignments;
using FluentValidation;

namespace CourseHub.Lab19.Validators
{
    public class AssignmentCreateDtoValidator : AbstractValidator<AssignmentCreateDto>
    {
        public AssignmentCreateDtoValidator()
        {
            RuleFor(x => x.CourseId)
                .GreaterThan(0)
                .WithMessage("CourseId must be greater than zero.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(200)
                .WithMessage("Title must be between 2 and 200 characters.");

            RuleFor(x => x.DueDate)
                .NotEmpty()
                .WithMessage("DueDate is required.");

            RuleFor(x => x.MaxMarks)
                .GreaterThan(0)
                .WithMessage("MaxMarks must be greater than zero.");

            RuleFor(x => x.CreatedBy)
                .GreaterThan(0)
                .WithMessage("CreatedBy must be greater than zero.");
        }
    }
}
