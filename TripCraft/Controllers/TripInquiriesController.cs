using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TripCraft.Data;
using TripCraft.Models;

namespace TripCraft.Controllers;

public class TripInquiriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public TripInquiriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var inquiries = await _context.TripInquiries
            .Include(t => t.TourPackage)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(inquiries);
    }

    public async Task<IActionResult> Create(int? tourPackageId)
    {
        var packages = await _context.TourPackages
            .Where(p => p.IsActive)
            .ToListAsync();

        ViewBag.TourPackageId = new SelectList(packages, "Id", "Title", tourPackageId);
        return View(new TripInquiry
        {
            TravelDate = DateTime.Today.AddDays(7),
            TravelersCount = 2
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TripInquiry inquiry)
    {
        if (!ModelState.IsValid)
        {
            var packages = await _context.TourPackages
                .Where(p => p.IsActive)
                .ToListAsync();
            ViewBag.TourPackageId = new SelectList(packages, "Id", "Title", inquiry.TourPackageId);
            return View(inquiry);
        }

        inquiry.CreatedAt = DateTime.UtcNow;
        _context.TripInquiries.Add(inquiry);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}