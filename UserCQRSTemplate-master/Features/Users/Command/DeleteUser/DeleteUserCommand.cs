using MediatR;

namespace UserCQRSTemplate.Features.Users.Command.DeleteUser
{
    public record DeleteUserCommand(Guid Id) : IRequest<bool>;
    
}
