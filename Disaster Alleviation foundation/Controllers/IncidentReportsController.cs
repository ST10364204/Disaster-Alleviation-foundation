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
    public class IncidentReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public IncidentReportsController(ApplicationDbContext db) => _db = db;

        // GET: /IncidentReports
        public async Task<IActionResult> Index()
        {
            var incidents = await _db.IncidentReports.Include(i => i.Reporter).OrderByDescending(i => i.ReportedAt).ToListAsync();
            return View(incidents);
        }

        // GET: /IncidentReports/Create
        public IActionResult Create() => View();

        // POST: /IncidentReports/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IncidentReport model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = User.FindFirstValue("http://schemas.microsoft.com/identity/claims/objectidentifier") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            model.ReporterId = userId;
            model.ReportedAt = DateTime.UtcNow;
            _db.IncidentReports.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /IncidentReports/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var incident = await _db.IncidentReports.Include(i => i.Reporter).FirstOrDefaultAsync(i => i.Id == id);
            if (incident == null) return NotFound();
            return View(incident);
        }
    }
}
