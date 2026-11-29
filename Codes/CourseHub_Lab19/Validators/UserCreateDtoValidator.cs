using CourseHub.Lab19.DTOs.Users;
using FluentValidation;

namespace CourseHub.Lab19.Validators
{
    public class UserCreateDtoValidator : AbstractValidator<UserCreateDto>
    {
        public UserCreateDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(100)
                .WithMessage("FullName must be between 2 and 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(150)
                .WithMessage("Email must be a valid email address and not exceed 150 characters.");

            RuleFor(x => x.RoleId)
                .GreaterThan(0)
                .WithMessage("RoleId must be greater than zero.");
        }
    }
}
