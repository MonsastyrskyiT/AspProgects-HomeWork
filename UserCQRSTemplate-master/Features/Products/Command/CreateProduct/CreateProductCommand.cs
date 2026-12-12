using MediatR;

namespace UserCQRSTemplate.Features.Products.Command.CreateProduct
{
    public record CreateProductCommand(
        string Name,
        string Description,
        decimal Price,
        int StockQuantity
    ) : IRequest<Guid>;
}
