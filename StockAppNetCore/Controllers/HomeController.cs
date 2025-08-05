using Microsoft.AspNetCore.Mvc;
using StockAppNetCore.Services;
using System.Runtime.CompilerServices;

namespace StockAppNetCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinHubService service;

        public HomeController(FinHubService service)
        {
            this.service = service;
        }
        [Route("/")]
        public async Task<IActionResult> Index()
        {

        await service.GetStockPrice();
            return View();
        }
    }
}
