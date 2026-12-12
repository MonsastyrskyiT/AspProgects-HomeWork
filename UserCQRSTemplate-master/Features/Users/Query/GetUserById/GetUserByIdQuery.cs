using MediatR;

namespace UserCQRSTemplate.Features.Users.Query.GetUserById
{
    public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;
    
}
