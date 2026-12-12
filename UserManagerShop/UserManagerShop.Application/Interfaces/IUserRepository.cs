using UserManagerShop.Domain.Entities;

namespace UserManagerShop.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task<bool> DeleteAsync(Guid id);
    }
}
