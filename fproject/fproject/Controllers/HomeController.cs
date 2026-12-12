using fproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace fproject.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new PersonViewModel();
            {
                model.Message = "welcome to my first project";
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult Index(PersonViewModel model)
        {
            if(!string.IsNullOrWhiteSpace(model.Name) && model.Birthday > 1900)
            {   
                int curent_year = DateTime.Now.Year;

                int age = curent_year - model.Birthday;
                model.AgeResult = $"Hello {model.Name}, you are {age} years old.";
                model.Message = "welcome to my first project";
            }
            else
            {
                model.AgeResult = $"Enter corect data";
                model.Message = "error on input data";
            }


            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
