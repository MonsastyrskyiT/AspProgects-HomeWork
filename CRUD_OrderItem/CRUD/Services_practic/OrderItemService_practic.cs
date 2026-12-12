using CRUD.DTO;
using CRUD.DTO_practic;
using CRUD.Models_practic;
using CRUD.Services;

namespace CRUD.Services_practic
{
    public class OrderItemService_practic : IOrderItemService_practic
    {
        private readonly IOrderService_practic _orderService;
        private readonly IProductService _productService;

        public OrderItemService_practic(IOrderService_practic orderService, IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        public List<OrderItemDTO_practic> GetAll(Guid orderId)
        {
            return FindOrder(orderId).Items.Select(ToDto).ToList();
        }

        public OrderItemDTO_practic GetById(Guid orderId, Guid id)
        {
            return ToDto(FindItem(orderId, id));
        }

        public OrderItemDTO_practic Create(Guid orderId, CreateOrderItemDTO_practic dto)
        {
            var order = FindOrder(orderId);
            var product = FindProduct(dto.ProductId);

            var item = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = dto.Quantity,
                Price = product.Price
            };

            order.Items.Add(item);
            return ToDto(item);
        }

        public void Update(Guid orderId, Guid id, UpdateOrderItemDTO_practic dto)
        {
            var item = FindItem(orderId, id);

            // Ціну фіксуємо на момент замовлення, змінюємо лише разом з товаром
            if (item.ProductId != dto.ProductId)
            {
                var product = FindProduct(dto.ProductId);
                item.ProductId = product.Id;
                item.ProductName = product.Name;
                item.Price = product.Price;
            }

            item.Quantity = dto.Quantity;
        }

        public void Delete(Guid orderId, Guid id)
        {
            var item = FindItem(orderId, id);
            FindOrder(orderId).Items.Remove(item);
        }

        private OrderDTO_practic FindOrder(Guid orderId) =>
            _orderService.GetAll().FirstOrDefault(o => o.Id == orderId)
            ?? throw new KeyNotFoundException($"Order not found by {orderId}");

        private OrderItem FindItem(Guid orderId, Guid id) =>
            FindOrder(orderId).Items.FirstOrDefault(i => i.Id == id)
            ?? throw new KeyNotFoundException($"Order item not found by {id}");

        private ProductsDTO FindProduct(Guid productId) =>
            _productService.GetAll().FirstOrDefault(p => p.Id == productId)
            ?? throw new KeyNotFoundException($"Product not found by {productId}");

        private static OrderItemDTO_practic ToDto(OrderItem item) => new()
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            Price = item.Price
        };
    }
}
