using UserManagerShop.Application.DTO;

namespace UserManagerShop.Application.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsersAsync();
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task<UserDto> CreateAsync(CreateUserDto user);
        Task<bool> DeleteAsync(Guid id);
    }
}
