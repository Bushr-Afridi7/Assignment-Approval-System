namespace AssignmentApprovalProject.ViewModels
{
    public class UserRowVM
    {
        public string Id { get; set; } = "";
        public string Email { get; set; } = "";
        public string UserName { get; set; } = "";
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
        public string Roles { get; set; } = "";
    }
}