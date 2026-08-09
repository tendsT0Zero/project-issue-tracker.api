using System.ComponentModel.DataAnnotations;

namespace ProjectIssueTracker.api.DTOs.ProjectRole
{
    public class AssignRoleDto
    {
        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}
