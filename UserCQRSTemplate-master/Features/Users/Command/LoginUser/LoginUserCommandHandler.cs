using MediatR;
using Microsoft.AspNetCore.Identity;
using UserCQRSTemplate.Entity;
using UserCQRSTemplate.Services;

namespace UserCQRSTemplate.Features.Users.Command.LoginUser
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserResult?>
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IJwtTokenService _tokenService;
        private readonly ILogger<LoginUserCommandHandler> _logger;

        public LoginUserCommandHandler(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IJwtTokenService tokenService,
            ILogger<LoginUserCommandHandler> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<LoginUserResult?> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email.Trim());
            if (user is null)
            {
                _logger.LogWarning("Login failed: unknown email");
                return null;
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Login failed for user {UserId}, locked out: {IsLockedOut}", user.Id, result.IsLockedOut);
                return null;
            }

            _logger.LogInformation("User {UserId} logged in with role {Role}", user.Id, user.Role);
            return new LoginUserResult(_tokenService.CreateToken(user, []));
        }
    }
}
