using MediatR;

namespace UserCQRSTemplate.Features.Users.Command.RegisterUser
{
    public record RegisterUserCommand(
        string FirstName,
        string Email,
        string Password
    ) : IRequest<Guid>;
}
