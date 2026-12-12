using fproject.Models;
using Microsoft.AspNetCore.Mvc;

namespace fproject.Controllers;

public class DiscountController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new DiscountViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(DiscountViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var price = model.Price!.Value;
        var savings = price * model.DiscountPercent!.Value / 100;
        model.FinalPrice = price - savings;
        model.Message = $"Ваша економія склала {savings:0.00} грн.";

        return View(model);
    }
}
