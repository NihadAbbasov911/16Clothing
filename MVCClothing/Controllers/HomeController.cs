using Microsoft.AspNetCore.Mvc;
using MVCClothing.DAL;
using MVCClothing.ViewModels;

namespace MVCClothing.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            HomeVM homeVM = new HomeVM
            {

                Products = _context.Products.ToList()
            };

            return View(homeVM);
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contacts()
        {
            return View();
        }

    }
}
