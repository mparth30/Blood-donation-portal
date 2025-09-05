using BloodDonationPortal.Data;
using BloodDonationPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationPortal.Controllers
{
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public RequestsController(ApplicationDbContext ctx) { _ctx = ctx; }

        public async Task<IActionResult> Index()
        {
            var requests = await _ctx.BloodRequests
                .OrderBy(r => r.NeededBy)
                .ToListAsync();
            return View(requests);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BloodRequest req)
        {
            if (!ModelState.IsValid) return View(req);
            _ctx.Add(req);
            await _ctx.SaveChangesAsync();
            TempData["Msg"] = "Request posted successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Match(int id)
        {
            var req = await _ctx.BloodRequests.FindAsync(id);
            if (req == null) return NotFound();

            var matches = await _ctx.Donors
                .Where(d => d.BloodGroup == req.BloodGroup && d.City.ToLower() == req.City.ToLower() && d.IsAvailable)
                .OrderBy(d => d.FullName)
                .ToListAsync();

            ViewBag.Request = req;
            return View(matches);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var req = await _ctx.BloodRequests.FindAsync(id);
            if (req == null) return NotFound();
            return View(req);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var req = await _ctx.BloodRequests.FindAsync(id);
            if (req != null)
            {
                _ctx.BloodRequests.Remove(req);
                await _ctx.SaveChangesAsync();
            }
            TempData["Msg"] = "Request removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}
