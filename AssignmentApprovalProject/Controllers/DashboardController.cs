using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssignmentApprovalProject.Data;
using AssignmentApprovalProject.Models;

namespace AssignmentApprovalProject.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        // =====================================================
        // MAIN ENTRY (Auto Redirect based on Role)
        // =====================================================
        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Admin");

            if (User.IsInRole("HOD"))
                return RedirectToAction("HOD");

            if (User.IsInRole("Teacher"))
                return RedirectToAction("Teacher");

            if (User.IsInRole("Student"))
                return RedirectToAction("Student");

            return RedirectToAction("Index", "Home");
        }

        // =====================================================
        // ADMIN DASHBOARD
        // =====================================================
        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            ViewBag.TotalUsers = _db.Users.Count();
            ViewBag.TotalAssignments = _db.Assignments.Count();
            ViewBag.TotalTeachers = _db.UserRoles.Count(r => r.RoleId ==
                _db.Roles.FirstOrDefault(x => x.Name == "Teacher").Id);

            return View();
        }

        // =====================================================
        // STUDENT DASHBOARD
        // =====================================================
        [Authorize(Roles = "Student")]
        public IActionResult Student()
        {
            var userId = User.GetUserId();

            ViewBag.Total = _db.Assignments.Count(a => a.StudentId == userId);
            ViewBag.Approved = _db.Assignments.Count(a => a.StudentId == userId && a.HODStatus == "Approved");
            ViewBag.Rejected = _db.Assignments.Count(a => a.StudentId == userId && a.HODStatus == "Rejected");
            ViewBag.Pending = _db.Assignments.Count(a => a.StudentId == userId && a.HODStatus == "Pending");

            return View();
        }

        // =====================================================
        // TEACHER DASHBOARD
        // =====================================================
        [Authorize(Roles = "Teacher")]
        public IActionResult Teacher()
        {
            var teacherId = User.GetUserId();

            ViewBag.TotalSubmissions = _db.Assignments.Count();
            ViewBag.Accepted = _db.Assignments.Count(a => a.TeacherStatus == "Approved");
            ViewBag.Rejected = _db.Assignments.Count(a => a.TeacherStatus == "Rejected");

            return View();
        }

        // =====================================================
        // HOD DASHBOARD
        // =====================================================
        [Authorize(Roles = "HOD")]
        public IActionResult HOD()
        {
            ViewBag.Pending = _db.Assignments
                .Count(a => a.TeacherStatus == "Approved" && a.HODStatus == "Pending");

            ViewBag.Approved = _db.Assignments
                .Count(a => a.HODStatus == "Approved");

            ViewBag.Rejected = _db.Assignments
                .Count(a => a.HODStatus == "Rejected");

            ViewBag.TotalFinal = ViewBag.Approved + ViewBag.Rejected;

            return View();
        }
    }

    // =====================================================
    // EXTENSION METHOD (UserId helper)
    // =====================================================
    public static class IdentityExtensions
    {
        public static string GetUserId(this System.Security.Claims.ClaimsPrincipal user)
        {
            return user.Claims.FirstOrDefault(c =>
                c.Type.Contains("nameidentifier"))?.Value;
        }
    }
}