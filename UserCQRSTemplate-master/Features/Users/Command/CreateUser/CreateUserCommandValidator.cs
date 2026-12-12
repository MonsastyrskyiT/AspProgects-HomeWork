using FluentValidation;

using UserCQRSTemplate.Entity;

namespace UserCQRSTemplate.Features.Users.Command.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator() 
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(50).WithMessage("Max length 50 symbols");

            RuleFor(x => x.Email)
               .NotEmpty().WithMessage("Name is required")
               .EmailAddress().WithMessage("Invalid format for email");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required");

            RuleFor(x => x.Role)
                .Must(r => r is UserRoles.User or UserRoles.Admin)
                .WithMessage("Role must be User or Admin");

        }
    }
}
