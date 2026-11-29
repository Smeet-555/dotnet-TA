using CourseHub.Lab25.DTOs.Submissions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab25.Data;

namespace CourseHub.Lab25.Validators
{
    public class SubmissionCreateDtoValidator : AbstractValidator<SubmissionCreateDto>
    {
        private readonly CourseHubDbContext _context;

        public SubmissionCreateDtoValidator(CourseHubDbContext context)
        {
            _context = context;

            RuleFor(x => x.AssignmentId)
                .GreaterThan(0)
                .WithMessage("AssignmentId must be greater than zero.")
                .MustAsync(async (assignmentId, cancellationToken) =>
                {
                    return await _context.Assignments
                        .AnyAsync(a =>
                            a.AssignmentId == assignmentId &&
                            !a.IsDeleted,
                            cancellationToken);
                })
                .WithMessage("The selected assignment does not exist or is deleted.");

            RuleFor(x => x.StudentId)
                .GreaterThan(0)
                .WithMessage("StudentId must be greater than zero.")
                .MustAsync(async (studentId, cancellationToken) =>
                {
                    int studentRoleId = await _context.Roles
                        .Where(r => r.RoleName == "Student")
                        .Select(r => r.RoleId)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (studentRoleId == 0)
                    {
                        return false;
                    }

                    return await _context.Users.AnyAsync(u =>
                        u.UserId == studentId &&
                        u.RoleId == studentRoleId &&
                        !u.IsDeleted,
                        cancellationToken);
                })
                .WithMessage("StudentId must belong to a non-deleted Student user.");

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
