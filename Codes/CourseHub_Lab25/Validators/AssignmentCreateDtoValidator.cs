using CourseHub.Lab25.DTOs.Assignments;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab25.Data;

namespace CourseHub.Lab25.Validators
{
    public class AssignmentCreateDtoValidator : AbstractValidator<AssignmentCreateDto>
    {
        private readonly CourseHubDbContext _context;

        public AssignmentCreateDtoValidator(CourseHubDbContext context)
        {
            _context = context;

            RuleFor(x => x.CourseId)
                .GreaterThan(0)
                .WithMessage("CourseId must be greater than zero.")
                .MustAsync(async (courseId, cancellationToken) =>
                {
                    return await _context.Courses
                        .AnyAsync(c =>
                            c.CourseId == courseId &&
                            !c.IsDeleted,
                            cancellationToken);
                })
                .WithMessage("The selected course does not exist or is deleted.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(200)
                .WithMessage("Title must be between 2 and 200 characters.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .When(x => x.MaxMarks > 50)
                .WithMessage("Description is required when MaxMarks is greater than 50.");

            RuleFor(x => x.DueDate)
                .NotEmpty()
                .WithMessage("DueDate is required.")
                .Must(dueDate => dueDate > DateTime.UtcNow)
                .WithMessage("Due date must be in the future.");

            RuleFor(x => x.MaxMarks)
                .GreaterThan(0)
                .WithMessage("MaxMarks must be greater than zero.");

            RuleFor(x => x.CreatedBy)
                .GreaterThan(0)
                .WithMessage("CreatedBy must be greater than zero.");
        }
    }
}
