using System.ComponentModel.DataAnnotations;

namespace CRUD.DTO_practic
{
    public class UpdateOrderItemDTO_practic
    {
        public Guid ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Кількість має бути більшою за 0.")]
        public int Quantity { get; set; }
    }
}
