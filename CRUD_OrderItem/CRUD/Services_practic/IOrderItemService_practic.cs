using CRUD.DTO_practic;

namespace CRUD.Services_practic
{
    public interface IOrderItemService_practic
    {
        List<OrderItemDTO_practic> GetAll(Guid orderId);
        OrderItemDTO_practic GetById(Guid orderId, Guid id);
        OrderItemDTO_practic Create(Guid orderId, CreateOrderItemDTO_practic dto);
        void Update(Guid orderId, Guid id, UpdateOrderItemDTO_practic dto);
        void Delete(Guid orderId, Guid id);
    }
}
