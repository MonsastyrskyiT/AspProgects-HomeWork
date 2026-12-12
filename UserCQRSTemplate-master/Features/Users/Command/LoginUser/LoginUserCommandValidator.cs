using FluentValidation;

namespace UserCQRSTemplate.Features.Users.Command.LoginUser
{
    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(command => command.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email address");

            RuleFor(command => command.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}
