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

    public async Task<IActionResult> Index()
    {
        var packages = await _context.TourPackages
    .Where(p => p.IsActive)
    .OrderByDescending(p => p.CreatedAt)
    .ToListAsync();

        return View(packages);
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