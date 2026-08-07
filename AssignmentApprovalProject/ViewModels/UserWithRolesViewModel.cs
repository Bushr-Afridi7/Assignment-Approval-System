using AssignmentApprovalProject.Models;

namespace AssignmentApprovalProject.Models.ViewModels
{
    public class UserWithRolesViewModel
    {
        public ApplicationUser User { get; set; }
        public List<string> Roles { get; set; }
    }
}