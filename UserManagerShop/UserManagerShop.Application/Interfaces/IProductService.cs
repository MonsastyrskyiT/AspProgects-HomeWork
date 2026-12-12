using UserManagerShop.Application.DTO;

namespace UserManagerShop.Application.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<ProductDto> CreateAsync(CreateProductDto product);
        Task<bool> DeleteAsync(Guid id);
    }
}

