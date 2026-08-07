
using AssignmentApprovalProject.Data;
using AssignmentApprovalProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApprovalProject.ViewComponents
{
    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationBellViewComponent(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // ✅ correct principal in ViewComponent
            var principal = UserClaimsPrincipal;

            if (principal?.Identity == null || !principal.Identity.IsAuthenticated)
                return View(0);

            // ✅ show only for Student
            if (!principal.IsInRole("Student"))
                return View(0);

            var userId = _userManager.GetUserId(principal);

            var unreadCount = await _db.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);

            return View(unreadCount);
        }
    }
}