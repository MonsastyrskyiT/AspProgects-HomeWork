using MediatR;
using Microsoft.EntityFrameworkCore;
using UserCQRSTemplate.Data;

namespace UserCQRSTemplate.Features.Products.Query.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        private readonly AppDbContext _dbContext;

        public GetProductByIdQueryHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProductDto?> Handle(
            GetProductByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Products
                .AsNoTracking()
                .Where(product => product.Id == request.Id)
                .Select(product => new ProductDto(
                    product.Id,
                    product.Name,
                    product.Description,
                    product.Price,
                    product.StockQuantity,
                    product.CreatedAt))
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
