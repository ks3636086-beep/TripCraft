using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripCraft.Data;
using TripCraft.Models;

namespace TripCraft.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        public IActionResult Login(AdminUser model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Abhi testing ke liye simple check (baad mein DB se verify karenge)
            if (model.Username == "admin" && model.Password == "admin123")
            {
                HttpContext.Session.SetString("AdminUser", model.Username);
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid username or password!";
            return View(model);
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.AdminName = HttpContext.Session.GetString("AdminUser");
            ViewBag.TotalPackages = await _context.TourPackages.CountAsync();
            ViewBag.ActivePackages = await _context.TourPackages.CountAsync(p => p.IsActive);
            ViewBag.TotalInquiries = await _context.TripInquiries.CountAsync();
            return View();
        }

        // GET: /Admin/Packages
        
        public async Task<IActionResult> Packages()
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.AdminName = HttpContext.Session.GetString("AdminUser");
            ViewBag.UseAdminLayout = true;

            var list = await _context.TourPackages.OrderByDescending(p => p.Id).ToListAsync();
            return View("~/Views/TourPackages/Index.cshtml", list);
        }


        // GET: /Admin/CreatePackage
        [HttpGet]
        public IActionResult CreatePackage()
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.AdminName = HttpContext.Session.GetString("AdminUser");
            ViewBag.UseAdminLayout = true;
            return View("~/Views/TourPackages/Create.cshtml");
        }

        // POST: /Admin/CreatePackage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePackage(TourPackage package)
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.AdminName = HttpContext.Session.GetString("AdminUser");
                ViewBag.UseAdminLayout = true;
                return View("~/Views/TourPackages/Create.cshtml", package);
            }

            _context.TourPackages.Add(package);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Packages));
        }

        // GET: /Admin/Inquiries
        public async Task<IActionResult> Inquiries()
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.AdminName = HttpContext.Session.GetString("AdminUser");
            ViewBag.UseAdminLayout = true;

            var list = await _context.TripInquiries
                .Include(i => i.TourPackage)
                .OrderByDescending(i => i.Id)
                .ToListAsync();
            return View("~/Views/TripInquiries/Index.cshtml", list);
        }

        // GET: /Admin/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}