using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TripCraft.Models;
using TripCraft.Data;


namespace TripCraft.Controllers
{

    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var packages = await _context.TourPackages
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Take(4)
                .ToListAsync();

            ViewBag.Offers = await _context.Offers
        .Where(o => o.IsActive)
        .OrderByDescending(o => o.CreatedAt)
        .ToListAsync();

            ViewBag.PopularDestinations = await _context.Destinations
                .Where(d => d.IsActive)
                .OrderBy(d => d.DisplayOrder)
                .ThenByDescending(d => d.Id)
                .ToListAsync();

            return View(packages);
        }

        public IActionResult About()
        {
            return View();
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
