using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AssignmentApprovalProject.ViewModels
{
    public class AssignmentCreateVM
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = "";

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public IFormFile File { get; set; } = default!;
    }
}