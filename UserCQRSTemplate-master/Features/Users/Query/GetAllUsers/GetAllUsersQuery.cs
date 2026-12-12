using MediatR;
using UserCQRSTemplate.Features.Users.Query.GetUserById;

namespace UserCQRSTemplate.Features.Users.Query.GetAllUsers
{
    public record GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>;
}
