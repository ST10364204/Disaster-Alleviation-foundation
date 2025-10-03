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
    public class VolunteersController : Controller
    {
        private readonly ApplicationDbContext _db;
        public VolunteersController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var vols = await _db.Volunteers.Include(v => v.Tasks).ToListAsync();
            return View(vols);
        }

        public IActionResult Register() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Volunteer model)
        {
            if (!ModelState.IsValid) return View(model);
            var userId = User.FindFirstValue("http://schemas.microsoft.com/identity/claims/objectidentifier") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            model.UserId = userId;
            _db.Volunteers.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Assign task to volunteer (simple)
        [HttpPost]
        public async Task<IActionResult> AssignTask(int taskId, int volunteerId)
        {
            var task = await _db.VolunteerTasks.FindAsync(taskId);
            var vol = await _db.Volunteers.FindAsync(volunteerId);
            if (task == null || vol == null) return NotFound();
            task.VolunteerId = vol.Id;
            task.Status = "Assigned";
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
