using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripCraft.Data;
using TripCraft.Models;

namespace TripCraft.Controllers
{
    public class DestinationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DestinationsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool IsAdminLoggedIn() => !string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser"));

        public async Task<IActionResult> Index()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Admin");

            var list = await _context.Destinations
                .OrderBy(d => d.DisplayOrder)
                .ThenByDescending(d => d.Id)
                .ToListAsync();

            return View(list);
        }

        public IActionResult Create()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Admin");
            return View(new Destination());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Destination model, IFormFile? imageFile)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Admin");

            if (!ModelState.IsValid) return View(model);

            if (imageFile != null && imageFile.Length > 0)
            {
                model.ImageUrl = await SaveImageAsync(imageFile);
            }

            _context.Destinations.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Admin");

            var item = await _context.Destinations.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Destination model, IFormFile? imageFile)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Admin");
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid) return View(model);

            var existing = await _context.Destinations.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = model.Name;
            existing.Location = model.Location;
            existing.Description = model.Description;
            existing.StartingPrice = model.StartingPrice;
            existing.IsActive = model.IsActive;
            existing.DisplayOrder = model.DisplayOrder;

            if (imageFile != null && imageFile.Length > 0)
            {
                existing.ImageUrl = await SaveImageAsync(imageFile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Admin");

            var item = await _context.Destinations.FindAsync(id);
            if (item != null)
            {
                _context.Destinations.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "images", "destinations");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(folder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/destinations/{fileName}";
        }
    }
}