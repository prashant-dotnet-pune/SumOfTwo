using Microsoft.AspNetCore.Mvc;
using SumOfTwo.Models;

namespace SumOfTwo.Controllers
{
    public class AddController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(AddModel am)
        {
            am.result = am.first + am.second;
            return View(am);

        }
    }
}
