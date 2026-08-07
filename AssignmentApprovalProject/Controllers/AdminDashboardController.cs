using Microsoft.AspNetCore.Mvc;

namespace AssignmentApprovalProject.Controllers
{
    public class AdminDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
