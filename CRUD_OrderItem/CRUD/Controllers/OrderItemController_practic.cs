using CRUD.DTO_practic;
using CRUD.Services_practic;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Controllers
{
    [ApiController]
    [Route("api/orders/{orderId:guid}/items")]
    public class OrderItemController_practic : ControllerBase
    {
        private readonly IOrderItemService_practic _itemService;

        public OrderItemController_practic(IOrderItemService_practic itemService)
        {
            _itemService = itemService;
        }

        [HttpGet]
        public IActionResult GetAll(Guid orderId)
        {
            try { return Ok(_itemService.GetAll(orderId)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid orderId, Guid id)
        {
            try { return Ok(_itemService.GetById(orderId, id)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPost]
        public IActionResult Create(Guid orderId, [FromBody] CreateOrderItemDTO_practic dto)
        {
            try
            {
                var item = _itemService.Create(orderId, dto);
                return CreatedAtAction(nameof(GetById), new { orderId, id = item.Id }, item);
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPut("{id:guid}")]
        public IActionResult Update(Guid orderId, Guid id, [FromBody] UpdateOrderItemDTO_practic dto)
        {
            try
            {
                _itemService.Update(orderId, id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid orderId, Guid id)
        {
            try
            {
                _itemService.Delete(orderId, id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }
    }
}
