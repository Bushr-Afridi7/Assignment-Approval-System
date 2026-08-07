using System.ComponentModel.DataAnnotations;
using AssignmentApprovalProject.Enums;

namespace AssignmentApprovalProject.Models
{
    public class Assignment
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = "";

        [MaxLength(1000)]
        public string? Description { get; set; }

        public string? FilePath { get; set; }

        public AssignmentStatus Status { get; set; } = AssignmentStatus.Submitted;

        // Student Relation
        public string StudentId { get; set; } = "";
        public ApplicationUser? Student { get; set; }

        // Teacher Assigned by Student
        public string? AssignedTeacherId { get; set; }
        public ApplicationUser? AssignedTeacher { get; set; }


        // Teacher Review
        public string? ReviewedByTeacherId { get; set; }
        public ApplicationUser? ReviewedByTeacher { get; set; }

        public string? TeacherRemarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }
        public string TeacherStatus { get; set; } = "Pending";   // Pending/Approved/Rejected
        public string HODStatus { get; set; } = "Pending";       // Pending/Approved/Rejected
        public string? HODRemarks { get; set; }
    }
  
    }