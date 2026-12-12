using MediatR;
using Microsoft.EntityFrameworkCore;
using UserCQRSTemplate.Data;

namespace UserCQRSTemplate.Features.Users.Query.GetUserById
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly AppDbContext _appDbContext;
        public GetUserByIdHandler(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _appDbContext.Users.AsNoTracking()
                .Where(u => u.Id == request.Id)
                .Select(u => new UserDto(u.Id, u.FirstName, u.Email ?? string.Empty, u.Role, u.CreatedAt))
                .FirstOrDefaultAsync(cancellationToken);

        }
    }
}
