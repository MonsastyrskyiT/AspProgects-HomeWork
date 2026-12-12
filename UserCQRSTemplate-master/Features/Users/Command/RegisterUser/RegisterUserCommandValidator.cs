using FluentValidation;

namespace UserCQRSTemplate.Features.Users.Command.RegisterUser
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(command => command.FirstName)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(50).WithMessage("Name must not exceed 50 characters");

            RuleFor(command => command.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email address")
                .MaximumLength(256).WithMessage("Email must not exceed 256 characters");

            RuleFor(command => command.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}
