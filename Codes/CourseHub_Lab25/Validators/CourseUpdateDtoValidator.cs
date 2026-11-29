using CourseHub.Lab25.DTOs.Courses;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab25.Data;

namespace CourseHub.Lab25.Validators
{
    public class CourseUpdateDtoValidator : AbstractValidator<CourseUpdateDto>
    {
        private readonly CourseHubDbContext _context;

        public CourseUpdateDtoValidator(CourseHubDbContext context)
        {
            _context = context;

            RuleFor(x => x.CourseCode)
                .NotEmpty()
                .WithMessage("Course code is required.")
                .MaximumLength(20)
                .WithMessage("Course code cannot exceed 20 characters.")
                .Matches(@"^[0-9]{4}[A-Z]{2}[0-9]{3}$")
                .WithMessage("Course code must follow the format 2401CS521.")
                .DependentRules(() =>
                {
                    RuleFor(x => x.CourseCode)
                        .MustAsync(async (dto, courseCode, context, cancellationToken) =>
                        {
                            int currentCourseId =
                                context.RootContextData.TryGetValue("CurrentCourseId", out var value)
                                    ? Convert.ToInt32(value)
                                    : 0;

                            bool exists = await _context.Courses.AnyAsync(c =>
                                c.CourseCode == courseCode &&
                                c.CourseId != currentCourseId,
                                cancellationToken);

                            return !exists;
                        })
                        .WithMessage("This course code is already in use.");
                });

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
                .WithMessage("FacultyId must be greater than zero.")
                .MustAsync(async (facultyId, cancellationToken) =>
                {
                    int facultyRoleId = await _context.Roles
                        .Where(r => r.RoleName == "Faculty")
                        .Select(r => r.RoleId)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (facultyRoleId == 0)
                    {
                        return false;
                    }

                    return await _context.Users.AnyAsync(u =>
                        u.UserId == facultyId &&
                        u.RoleId == facultyRoleId &&
                        u.IsActive &&
                        !u.IsDeleted,
                        cancellationToken);
                })
                .WithMessage("FacultyId must belong to an active, non-deleted Faculty user.");
        }
    }
}
