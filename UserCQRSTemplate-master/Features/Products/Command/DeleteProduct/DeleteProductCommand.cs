using MediatR;

namespace UserCQRSTemplate.Features.Products.Command.DeleteProduct
{
    public record DeleteProductCommand(Guid Id) : IRequest<bool>;
}
