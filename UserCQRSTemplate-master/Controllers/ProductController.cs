using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UserCQRSTemplate.Entity;
using UserCQRSTemplate.Features.Products.Command.CreateProduct;
using UserCQRSTemplate.Features.Products.Command.DeleteProduct;
using UserCQRSTemplate.Features.Products.Command.UpdateProduct;
using UserCQRSTemplate.Features.Products.Query.GetProductById;
using UserCQRSTemplate.Features.Products.Query.GetProducts;

namespace UserCQRSTemplate.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly ISender _sender;

        public ProductController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var products = await _sender.Send(new GetProductsQuery(), cancellationToken);
            return Ok(products);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var product = await _sender.Send(new GetProductByIdQuery(id), cancellationToken);
            return product is not null ? Ok(product) : NotFound();
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateProductCommand command,
            CancellationToken cancellationToken)
        {
            var productId = await _sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = productId }, new { Id = productId });
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateProductRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateProductCommand(
                id,
                request.Name,
                request.Description,
                request.Price,
                request.StockQuantity);

            var updated = await _sender.Send(command, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _sender.Send(new DeleteProductCommand(id), cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }

    public record UpdateProductRequest(
        string Name,
        string Description,
        decimal Price,
        int StockQuantity
    );
}
