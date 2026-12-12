using System.ComponentModel.DataAnnotations;

namespace fproject.Models;

public class DiscountViewModel
{
    [Required(ErrorMessage = "Вкажіть ціну товару.")]
    [Range(0, double.MaxValue, ErrorMessage = "Ціна не може бути від'ємною.")]
    [Display(Name = "Ціна товару, грн")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Вкажіть відсоток знижки.")]
    [Range(0, 100, ErrorMessage = "Відсоток знижки має бути від 0 до 100.")]
    [Display(Name = "Знижка, %")]
    public decimal? DiscountPercent { get; set; }

    public decimal FinalPrice { get; set; }

    public string? Message { get; set; }
}
