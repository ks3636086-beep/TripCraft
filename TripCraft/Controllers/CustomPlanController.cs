using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripCraft.Data;
using TripCraft.Models;

namespace TripCraft.Controllers
{
    public class CustomPlanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomPlanController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Create(string? destination = null)
        {
            ViewBag.Destinations = await _context.Destinations
                .OrderBy(d => d.Name)
                .ToListAsync();

            var model = new CustomTourRequest
            {
                Destination = destination ?? string.Empty,
                TravelDate = DateTime.Today.AddDays(7)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomTourRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Destinations = await _context.Destinations
                    .OrderBy(d => d.Name)
                    .ToListAsync();

                return View(request);
            }

            request.Status = "Pending";
            request.CreatedAt = DateTime.Now;

            _context.CustomTourRequests.Add(request);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your customized tour request has been submitted!";
            return RedirectToAction(nameof(Success), new { id = request.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var request = await _context.CustomTourRequests.FirstOrDefaultAsync(r => r.Id == id);
            if (request == null)
                return NotFound();

            return View(request);
        }

        // GET: /CustomPlan/AdminRequests (ya apne Admin controller mein bhi rakh sakte ho)
        [HttpGet]
        public async Task<IActionResult> AdminRequests()
        {
            var requests = await _context.CustomTourRequests
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(requests);
        }

        // POST: /CustomPlan/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var request = await _context.CustomTourRequests.FindAsync(id);
            if (request == null)
                return NotFound();

            var allowedStatuses = new[] { "Pending", "Accepted", "Rejected", "Quoted" };
            if (allowedStatuses.Contains(status))
            {
                request.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Request #{id} marked as {status}.";
            }

            return RedirectToAction(nameof(AdminRequests));
        }

        // POST: /CustomPlan/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _context.CustomTourRequests.FindAsync(id);
            if (request != null)
            {
                _context.CustomTourRequests.Remove(request);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Request #{id} deleted.";
            }

            return RedirectToAction(nameof(AdminRequests));
        }
    }
}