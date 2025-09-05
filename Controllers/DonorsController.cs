using BloodDonationPortal.Data;
using BloodDonationPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationPortal.Controllers
{
    public class DonorsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public DonorsController(ApplicationDbContext ctx) { _ctx = ctx; }

        public async Task<IActionResult> Index(string? city, BloodGroup? group)
        {
            var query = _ctx.Donors.AsQueryable();
            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(d => d.City.ToLower().Contains(city.ToLower()));
            if (group.HasValue)
                query = query.Where(d => d.BloodGroup == group);
            var donors = await query.OrderByDescending(d => d.IsAvailable).ThenBy(d => d.City).ToListAsync();
            ViewBag.City = city;
            ViewBag.Group = group;
            return View(donors);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Donor donor)
        {
            if (!ModelState.IsValid) return View(donor);
            _ctx.Add(donor);
            await _ctx.SaveChangesAsync();
            TempData["Msg"] = "Donor registered successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var donor = await _ctx.Donors.FindAsync(id);
            if (donor == null) return NotFound();
            return View(donor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Donor donor)
        {
            if (id != donor.Id) return NotFound();
            if (!ModelState.IsValid) return View(donor);
            _ctx.Update(donor);
            await _ctx.SaveChangesAsync();
            TempData["Msg"] = "Donor updated!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var donor = await _ctx.Donors.FindAsync(id);
            if (donor == null) return NotFound();
            return View(donor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donor = await _ctx.Donors.FindAsync(id);
            if (donor != null)
            {
                _ctx.Donors.Remove(donor);
                await _ctx.SaveChangesAsync();
            }
            TempData["Msg"] = "Donor deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
