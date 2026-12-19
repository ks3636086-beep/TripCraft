using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripCraft.Data;
using TripCraft.Models;

namespace TripCraft.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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
        public async Task<IActionResult> CreatePackage(TourPackage package, IFormFile? imageFile)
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

            if (imageFile != null && imageFile.Length > 0)
            {
                package.Image = await SavePackageImageAsync(imageFile);
            }

            package.CreatedAt = DateTime.Now;
            _context.TourPackages.Add(package);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Packages));
        }

        // GET: /Admin/EditPackage/5
        [HttpGet]
        public async Task<IActionResult> EditPackage(int id)
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
            {
                return RedirectToAction("Login");
            }

            var package = await _context.TourPackages.FindAsync(id);
            if (package == null)
            {
                return NotFound();
            }

            ViewBag.AdminName = HttpContext.Session.GetString("AdminUser");
            ViewBag.UseAdminLayout = true;
            return View("~/Views/TourPackages/Edit.cshtml", package);
        }

        // POST: /Admin/EditPackage/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPackage(int id, TourPackage package, IFormFile? imageFile)
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
                return RedirectToAction("Login");

            if (id != package.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.AdminName = HttpContext.Session.GetString("AdminUser");
                ViewBag.UseAdminLayout = true;
                return View("~/Views/TourPackages/Edit.cshtml", package);
            }

            var existing = await _context.TourPackages.FindAsync(id);
            if (existing == null) return NotFound();

            if (imageFile != null && imageFile.Length > 0)
            {
                existing.Image = await SavePackageImageAsync(imageFile);
            }
            else if (!string.IsNullOrWhiteSpace(package.Image))
            {
                existing.Image = package.Image;
            }

            existing.Title = package.Title;
            existing.Destination = package.Destination;
            existing.Days = package.Days;
            existing.Nights = package.Nights;
            existing.Price = package.Price;
            existing.Description = package.Description;
            existing.Includes = package.Includes;
            existing.Excludes = package.Excludes;
            existing.IsActive = package.IsActive;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Packages));
        }

        // POST: /Admin/DeletePackage/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePackage(int id)
        {
            if (HttpContext.Session.GetString("AdminUser") == null)
            {
                return RedirectToAction("Login");
            }

            var package = await _context.TourPackages.FindAsync(id);
            if (package != null)
            {
                _context.TourPackages.Remove(package);
                await _context.SaveChangesAsync();
            }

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

        private async Task<string> SavePackageImageAsync(IFormFile imageFile)
        {
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext))
            {
                throw new InvalidOperationException("Only JPG, JPEG, PNG, and WEBP images are allowed.");
            }

            var folderPath = Path.Combine(_env.WebRootPath, "images", "packages");
            Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(folderPath, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/images/packages/{fileName}";
        }
    }
}