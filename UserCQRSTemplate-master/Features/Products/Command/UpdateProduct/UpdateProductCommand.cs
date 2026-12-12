using MediatR;

namespace UserCQRSTemplate.Features.Products.Command.UpdateProduct
{
    public record UpdateProductCommand(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        int StockQuantity
    ) : IRequest<bool>;
}
