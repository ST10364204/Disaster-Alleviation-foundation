using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Disaster_Alleviation_foundation.DATA;
using Disaster_Alleviation_foundation.Models;
using System.Security.Claims;

namespace Disaster_Alleviation_foundation.Controllers
{
    public class DonationsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DonationsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var donations = await _db.Donations.Include(d => d.Donor).OrderByDescending(d => d.DonatedAt).ToListAsync();
            return View(donations);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Donation donation)
        {
            if (!ModelState.IsValid) return View(donation);
            var userId = User.FindFirstValue("http://schemas.microsoft.com/identity/claims/objectidentifier") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            donation.DonorId = userId;
            donation.DonatedAt = DateTime.UtcNow;
            donation.Status = "Available";
            _db.Donations.Add(donation);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
