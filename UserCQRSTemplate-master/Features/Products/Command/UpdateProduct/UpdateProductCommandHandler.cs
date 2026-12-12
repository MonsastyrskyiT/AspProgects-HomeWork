using MediatR;
using UserCQRSTemplate.Data;

namespace UserCQRSTemplate.Features.Products.Command.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly AppDbContext _dbContext;

        public UpdateProductCommandHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(
            UpdateProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = await _dbContext.Products.FindAsync([request.Id], cancellationToken);

            if (product is null)
            {
                return false;
            }

            product.Name = request.Name.Trim();
            product.Description = request.Description.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
