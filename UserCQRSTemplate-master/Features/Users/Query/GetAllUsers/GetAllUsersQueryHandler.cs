using MediatR;
using Microsoft.EntityFrameworkCore;
using UserCQRSTemplate.Data;
using UserCQRSTemplate.Features.Users.Query.GetUserById;

namespace UserCQRSTemplate.Features.Users.Query.GetAllUsers
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
    {
        private readonly AppDbContext _dbContext;

        public GetAllUsersQueryHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<UserDto>> Handle(
            GetAllUsersQuery request,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Users
                .AsNoTracking()
                .OrderBy(u => u.FirstName)
                .Select(u => new UserDto(u.Id, u.FirstName, u.Email ?? string.Empty, u.Role, u.CreatedAt))
                .ToListAsync(cancellationToken);
        }
    }
}
