using System.ComponentModel.DataAnnotations;

namespace AssignmentApprovalProject.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = "";
        public ApplicationUser? User { get; set; }

        [Required, MaxLength(300)]
        public string Title { get; set; } = "";

        [Required, MaxLength(1000)]
        public string Message { get; set; } = "";

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
