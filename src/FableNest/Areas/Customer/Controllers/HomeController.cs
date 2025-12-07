using FableNest.DataAccess.Data;
using FableNest.Models;
using FableNest.Models.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FableNest.Areas.Customer.Controllers
{
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    [Area("Customer")] 
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDBContext _db;
        public HomeController(ILogger<HomeController> logger , ApplicationDBContext db)
        {
            _logger = logger;
            _db = db;

        }

        public IActionResult Index()
        {
            List<Product> prod = _db.Product
                             .Include(p => p.Cat)
                             .ToList();

            return View(prod);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        private string GetDebuggerDisplay()
        {
            return ToString();
        }
    }
}

