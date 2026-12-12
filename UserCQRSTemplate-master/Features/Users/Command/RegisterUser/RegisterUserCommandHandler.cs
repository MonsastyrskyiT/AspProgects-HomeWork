using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserCQRSTemplate.Data;
using UserCQRSTemplate.Entity;

namespace UserCQRSTemplate.Features.Users.Command.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly AppDbContext _dbContext;
        private readonly UserManager<User> _userManager;

        public RegisterUserCommandHandler(AppDbContext dbContext, UserManager<User> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim();
            var normalizedEmail = _userManager.NormalizeEmail(email);
            var emailExists = await _dbContext.Users.AnyAsync(
                user => user.Email != null && user.Email.ToUpper() == normalizedEmail,
                cancellationToken);

            if (emailExists)
            {
                throw new InvalidOperationException("A user with this email already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName.Trim(),
                UserName = email,
                Email = email,
                Role = UserRoles.User,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName"))
                {
                    throw new InvalidOperationException("A user with this email already exists");
                }

                throw new ValidationException(result.Errors.Select(
                    error => new ValidationFailure(error.Code, error.Description)));
            }

            return user.Id;
        }
    }
}
