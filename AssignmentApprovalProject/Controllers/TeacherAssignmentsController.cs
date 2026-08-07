using AssignmentApprovalProject.Data;
using AssignmentApprovalProject.Enums;
using AssignmentApprovalProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApprovalProject.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherAssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherAssignmentsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var teacherId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(teacherId))
            {
                return Unauthorized();
            }

            var assignments = await _context.Assignments
                .Include(a => a.Student)
                .Include(a => a.AssignedTeacher)
                .Where(a => a.AssignedTeacherId == teacherId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(assignments);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var teacherId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(teacherId))
            {
                return Unauthorized();
            }

            var assignment = await _context.Assignments
                .Include(a => a.Student)
                .Include(a => a.AssignedTeacher)
                .FirstOrDefaultAsync(a => a.Id == id && a.AssignedTeacherId == teacherId);

            if (assignment == null)
            {
                return NotFound();
            }

            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string? remarks)
        {
            var teacherId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(teacherId))
            {
                return Unauthorized();
            }

            var assignment = await _context.Assignments
                .FirstOrDefaultAsync(a => a.Id == id && a.AssignedTeacherId == teacherId);

            if (assignment == null)
            {
                return NotFound();
            }

            assignment.TeacherStatus = "Approved";
            assignment.TeacherRemarks = remarks;
            assignment.ReviewedAt = DateTime.Now;
            assignment.HODStatus = "Pending";
            assignment.Status = AssignmentStatus.InProgress;

            // Notify student
            _context.Notifications.Add(new Notification
            {
                UserId = assignment.StudentId,
                Title = "Assignment Approved by Teacher",
                Message = "Your assignment has been approved by the teacher and sent to HOD for final approval.",
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            // Notify all HODs
            var hodUsers = await _userManager.GetUsersInRoleAsync("HOD");
            foreach (var hod in hodUsers)
            {
                _context.Notifications.Add(new Notification
                {
                    UserId = hod.Id,
                    Title = "Assignment Waiting for Final Approval",
                    Message = "A teacher approved an assignment. It is now waiting for your final approval.",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Assignment approved successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? remarks)
        {
            var teacherId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(teacherId))
            {
                return Unauthorized();
            }

            var assignment = await _context.Assignments
                .FirstOrDefaultAsync(a => a.Id == id && a.AssignedTeacherId == teacherId);

            if (assignment == null)
            {
                return NotFound();
            }

            assignment.TeacherStatus = "Rejected";
            assignment.TeacherRemarks = remarks;
            assignment.ReviewedAt = DateTime.Now;
            assignment.Status = AssignmentStatus.Rejected;

            _context.Notifications.Add(new Notification
            {
                UserId = assignment.StudentId,
                Title = "Assignment Rejected by Teacher",
                Message = "Your assignment has been rejected by the teacher. Remarks: " + (remarks ?? "No remarks provided."),
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Assignment rejected successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}