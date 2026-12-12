using MediatR;

namespace UserCQRSTemplate.Features.Users.Command.LoginUser
{
    public record LoginUserCommand(string Email, string Password) : IRequest<LoginUserResult?>;

    public record LoginUserResult(string AccessToken);
}
