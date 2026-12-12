using System.ComponentModel.DataAnnotations;

namespace CRUD.DTO_practic
{
    public class CreateOrderItemDTO_practic
    {
        public Guid ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Кількість має бути більшою за 0.")]
        public int Quantity { get; set; }
    }
}
