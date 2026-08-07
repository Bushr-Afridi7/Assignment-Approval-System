using AssignmentApprovalProject.Data;
using AssignmentApprovalProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApprovalProject.Controllers
{
    [Authorize(Roles = "HOD")]
    public class HodAssignmentsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HodAssignmentsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Teacher approved -> waiting for HOD final review
        public async Task<IActionResult> Pending()
        {
            var list = await _db.Assignments
                .Where(a => a.TeacherStatus == "Approved" && a.HODStatus == "Pending")
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(list);
        }

        // ✅ Details page for HOD
        public async Task<IActionResult> Details(int id)
        {
            var a = await _db.Assignments.FirstOrDefaultAsync(x => x.Id == id);
            if (a == null) return NotFound();
            return View(a);
        }

        // ✅ Final Approve by HOD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string? remarks)
        {
            var a = await _db.Assignments.FirstOrDefaultAsync(x => x.Id == id);
            if (a == null) return NotFound();

            a.HODStatus = "Approved";
            a.HODRemarks = remarks;
            a.ReviewedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            await NotifyStudent(a.StudentId, $"✅ Final Approved by HOD: {a.Title}");
            return RedirectToAction(nameof(Pending));
        }

        // ✅ Final Reject by HOD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? remarks)
        {
            var a = await _db.Assignments.FirstOrDefaultAsync(x => x.Id == id);
            if (a == null) return NotFound();

            a.HODStatus = "Rejected";
            a.HODRemarks = remarks;
            a.ReviewedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            await NotifyStudent(a.StudentId, $"❌ Final Rejected by HOD: {a.Title}");
            return RedirectToAction(nameof(Pending));
        }

        // ✅ Notification helper (your Notifications table assumed)
        private async Task NotifyStudent(string studentId, string message)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = studentId,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
        }
    }
}