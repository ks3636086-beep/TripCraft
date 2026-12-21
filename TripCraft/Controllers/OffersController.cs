using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripCraft.Data;
using TripCraft.Models;

namespace TripCraft.Controllers;

public class OffersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public async Task<IActionResult> Index() =>
        View(await _context.Offers.OrderByDescending(o => o.CreatedAt).ToListAsync());

    public IActionResult Create() => View();
 
  

    public OffersController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Offer offer, IFormFile? imageFile)
    {
        if (imageFile == null || imageFile.Length == 0)
            ModelState.AddModelError("Image", "Please select an image.");

        if (!ModelState.IsValid) return View(offer);

        var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var ext = Path.GetExtension(imageFile!.FileName).ToLowerInvariant();
        if (!allowedExt.Contains(ext))
        {
            ModelState.AddModelError("Image", "Only JPG, PNG, or WEBP allowed.");
            return View(offer);
        }

        var folder = Path.Combine(_env.WebRootPath, "images", "offers");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await imageFile.CopyToAsync(stream);

        offer.Image = $"images/offers/{fileName}";
        offer.Category = (offer.Category ?? "holidays").Trim().ToLowerInvariant();
        offer.CreatedAt = DateTime.Now;

        _context.Offers.Add(offer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var offer = await _context.Offers.FindAsync(id);
        if (offer == null) return NotFound();
        return View(offer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Offer offer, IFormFile? imageFile)
    {
        if (id != offer.Id) return NotFound();

        var existing = await _context.Offers.FindAsync(id);
        if (existing == null) return NotFound();

        if (!ModelState.IsValid) return View(offer);

        if (imageFile != null && imageFile.Length > 0)
        {
            var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!allowedExt.Contains(ext))
            {
                ModelState.AddModelError("Image", "Only JPG, PNG, or WEBP allowed.");
                return View(offer);
            }

            var folder = Path.Combine(_env.WebRootPath, "images", "offers");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            await using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await imageFile.CopyToAsync(stream);

            existing.Image = $"images/offers/{fileName}";
        }

        existing.Title = offer.Title;
        existing.Description = offer.Description;
        existing.BadgeText = offer.BadgeText;
        existing.Category = (offer.Category ?? "holidays").Trim().ToLowerInvariant();
        existing.LinkUrl = offer.LinkUrl;
        existing.IsActive = offer.IsActive;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var offer = await _context.Offers.FindAsync(id);
        if (offer != null)
        {
            _context.Offers.Remove(offer);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}