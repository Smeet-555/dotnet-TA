using CourseHub.Lab19.DTOs.Courses;
using FluentValidation;

namespace CourseHub.Lab19.Validators
{
    public class CourseCreateDtoValidator : AbstractValidator<CourseCreateDto>
    {
        public CourseCreateDtoValidator()
        {
            RuleFor(x => x.CourseCode)
                .NotEmpty()
                .MaximumLength(20)
                .Matches(@"^[0-9]{4}[A-Z]{2}[0-9]{3}$")
                .WithMessage("CourseCode must match the format: 4 digits, 2 uppercase letters, 3 digits (e.g., 2401CS521).");

            RuleFor(x => x.CourseTitle)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(150)
                .WithMessage("CourseTitle must be between 2 and 150 characters.");

            RuleFor(x => x.Credits)
                .InclusiveBetween(1, 6)
                .WithMessage("Credits must be between 1 and 6.");

            RuleFor(x => x.FacultyId)
                .GreaterThan(0)
                .WithMessage("FacultyId must be greater than zero.");
        }
    }
}
