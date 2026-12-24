using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripCraft.Data;
using TripCraft.Models;

namespace TripCraft.Controllers;

public class TourPackagesController : Controller
{
    private readonly ApplicationDbContext _context;

    public TourPackagesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? destination, string? tripType, string? budget, int? days, int? travelers)
    {
        var query = _context.TourPackages
            .Where(p => p.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(destination))
        {
            var dest = destination.Trim();
            query = query.Where(p =>
                EF.Functions.Like(p.Destination, $"%{dest}%") ||
                EF.Functions.Like(p.Title, $"%{dest}%"));
        }

        if (!string.IsNullOrWhiteSpace(tripType))
        {
            query = query.Where(p => p.TripType != null && p.TripType.Contains(tripType));
        }

        if (!string.IsNullOrWhiteSpace(budget))
        {
            query = budget switch
            {
                "under-30000" => query.Where(p => p.Price < 30000),
                "30000-75000" => query.Where(p => p.Price >= 30000 && p.Price <= 75000),
                "above-75000" => query.Where(p => p.Price > 75000),
                _ => query
            };
        }

        if (days.HasValue)
        {
            query = days.Value switch
            {
                3 => query.Where(p => p.Days >= 3 && p.Days <= 5),
                6 => query.Where(p => p.Days >= 6 && p.Days <= 8),
                10 => query.Where(p => p.Days >= 10),
                _ => query
            };
        }

        var packages = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(packages);
    }

    // GET: /TourPackages/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var package = await _context.TourPackages
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (package == null)
        {
            return NotFound();
        }

        return View(package);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TourPackage package)
    {
        if (!ModelState.IsValid)
            return View(package);

        _context.TourPackages.Add(package);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}