using System.ComponentModel.DataAnnotations;

namespace AssignmentApprovalProject.ViewModels
{
    public class AssignmentReviewVM
    {
        public int AssignmentId { get; set; }

        [MaxLength(800)]
        public string? TeacherRemarks { get; set; }
    }
}