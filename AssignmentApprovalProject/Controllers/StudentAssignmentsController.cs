using AssignmentApprovalProject.Data;
using AssignmentApprovalProject.Enums;
using AssignmentApprovalProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApprovalProject.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentAssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public StudentAssignmentsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadTeachersDropDown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Assignment model, IFormFile? assignmentFile)
        {
            await LoadTeachersDropDown();

            var studentId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(studentId))
                return Unauthorized();

            model.StudentId = studentId;   // <-- is ko upar lao
            model.CreatedAt = DateTime.UtcNow;
            model.TeacherStatus = "Pending";
            model.HODStatus = "Pending";
            model.Status = AssignmentStatus.Submitted;

            if (string.IsNullOrEmpty(model.AssignedTeacherId))
            {
                ModelState.AddModelError("AssignedTeacherId", "Please select a teacher.");
            }

            if (!ModelState.IsValid)
                return View(model);

            if (assignmentFile != null && assignmentFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "assignments");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(assignmentFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await assignmentFile.CopyToAsync(stream);
                }

                model.FilePath = "/uploads/assignments/" + uniqueFileName;
            }

            _context.Assignments.Add(model);
            await _context.SaveChangesAsync();

            _context.Notifications.Add(new Notification
            {
                UserId = model.AssignedTeacherId,
                Title = "New Assignment Submitted",
                Message = "A student submitted an assignment for your review.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Assignment submitted successfully.";
            return RedirectToAction(nameof(MyAssignments));
        }

        [HttpGet]
        public async Task<IActionResult> MyAssignments()
        {
            var studentId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized();
            }

            var assignments = await _context.Assignments
                .Include(a => a.AssignedTeacher)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(assignments);
        }

        private async Task LoadTeachersDropDown()
        {
            var teachers = await _userManager.GetUsersInRoleAsync("Teacher");

            ViewBag.Teachers = teachers.Select(t => new SelectListItem
            {
                Value = t.Id,
                Text = !string.IsNullOrWhiteSpace(t.FullName) ? t.FullName : t.UserName
            }).ToList();
        }
    }
}