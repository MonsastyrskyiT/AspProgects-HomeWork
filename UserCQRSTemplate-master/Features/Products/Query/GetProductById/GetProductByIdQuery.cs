using MediatR;

namespace UserCQRSTemplate.Features.Products.Query.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
}
