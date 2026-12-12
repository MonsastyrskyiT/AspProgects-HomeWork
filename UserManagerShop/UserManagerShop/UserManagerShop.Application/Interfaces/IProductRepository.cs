using UserManagerShop.Domain.Entities;

namespace UserManagerShop.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(Guid id);
        Task<Product> CreateAsync(Product product);
        Task<bool> DeleteAsync(Guid id);
    }
}
