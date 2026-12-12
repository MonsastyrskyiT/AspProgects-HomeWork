using MediatR;
using Microsoft.EntityFrameworkCore;
using UserCQRSTemplate.Data;

namespace UserCQRSTemplate.Features.Products.Query.GetProducts
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
    {
        private readonly AppDbContext _dbContext;

        public GetProductsQueryHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<ProductDto>> Handle(
            GetProductsQuery request,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Products
                .AsNoTracking()
                .OrderBy(product => product.Name)
                .Select(product => new ProductDto(
                    product.Id,
                    product.Name,
                    product.Description,
                    product.Price,
                    product.StockQuantity,
                    product.CreatedAt))
                .ToListAsync(cancellationToken);
        }
    }
}
