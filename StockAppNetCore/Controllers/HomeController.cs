using Microsoft.AspNetCore.Mvc;
using StockAppNetCore.Services;
using System.Runtime.CompilerServices;

namespace StockAppNetCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyService service;

        public HomeController(MyService service)
        {
            this.service = service;
        }
        [Route("/")]
        public async Task<IActionResult> Index()
        {

        await service.Method();
            return View();
        }
    }
}
