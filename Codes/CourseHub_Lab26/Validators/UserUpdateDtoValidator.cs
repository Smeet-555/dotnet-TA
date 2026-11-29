using CourseHub.Lab26.DTOs.Users;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab26.Data;

namespace CourseHub.Lab26.Validators
{
    public class UserUpdateDtoValidator : AbstractValidator<UserUpdateDto>
    {
        private readonly CourseHubDbContext _context;

        public UserUpdateDtoValidator(CourseHubDbContext context)
        {
            _context = context;

            RuleFor(x => x.FullName)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(100)
                .WithMessage("FullName must be between 2 and 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(150)
                .WithMessage("Email must be a valid email address and not exceed 150 characters.")
                .MustAsync(async (dto, email, context, cancellationToken) =>
                {
                    int currentUserId =
                        context.RootContextData.TryGetValue("CurrentUserId", out var value)
                            ? Convert.ToInt32(value)
                            : 0;

                    bool exists = await _context.Users.AnyAsync(u =>
                        u.Email == email &&
                        u.UserId != currentUserId,
                        cancellationToken);

                    return !exists;
                })
                .WithMessage("This email address is already used by another user.");

            RuleFor(x => x.RoleId)
                .GreaterThan(0)
                .WithMessage("RoleId must be greater than zero.")
                .MustAsync(async (roleId, cancellationToken) =>
                {
                    return await _context.Roles
                        .AnyAsync(r => r.RoleId == roleId, cancellationToken);
                })
                .WithMessage("The selected role does not exist.");
        }
    }
}
