using Microsoft.AspNetCore.Mvc;
using StockAppNetCore.ServiceContracts;
using StockAppNetCore.Services;
using System.Runtime.CompilerServices;

namespace StockAppNetCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFinHubService _finhubService;

        public HomeController(IFinHubService finhubService)
        {
            this._finhubService = finhubService;
        }
        [Route("/")]
        public async Task<IActionResult> Index()
        {

            string stockSymbol = "AAPL";
            Dictionary<string,object> responseDict= await _finhubService.GetStockPrice(stockSymbol.ToUpper());
            Console.WriteLine($"Stock Symbol: {responseDict}");
            return View();
        }
    }
}
