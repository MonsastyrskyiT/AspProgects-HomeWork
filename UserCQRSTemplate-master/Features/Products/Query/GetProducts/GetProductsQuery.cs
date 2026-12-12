using MediatR;

namespace UserCQRSTemplate.Features.Products.Query.GetProducts
{
    public record GetProductsQuery : IRequest<IReadOnlyList<ProductDto>>;
}
