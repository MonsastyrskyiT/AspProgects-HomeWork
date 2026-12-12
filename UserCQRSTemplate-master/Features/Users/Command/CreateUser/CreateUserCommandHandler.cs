using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using FluentValidation.Results;
using UserCQRSTemplate.Data;
using UserCQRSTemplate.Entity;

namespace UserCQRSTemplate.Features.Users.Command.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly AppDbContext _dbContext;
        private readonly UserManager<User> _userManager;

        public CreateUserCommandHandler(AppDbContext dbContext, UserManager<User> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim();
            var normalizedEmail = _userManager.NormalizeEmail(email);
            var emailExists = await _dbContext.Users.AnyAsync(
                u => u.Email != null && u.Email.ToUpper() == normalizedEmail,
                cancellationToken);
            if (emailExists)
            {
                throw new InvalidOperationException($"User with email '{email}' already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                UserName = email,
                Email = email,
                Role = request.Role,
                CreatedAt = DateTime.UtcNow
            };
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName"))
                {
                    throw new InvalidOperationException($"User with email '{email}' already exists");
                }

                throw new ValidationException(result.Errors.Select(
                    error => new ValidationFailure(error.Code, error.Description)));
            }
            return user.Id;
        }
    }
}
