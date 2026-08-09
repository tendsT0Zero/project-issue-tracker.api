using System.ComponentModel.DataAnnotations;

namespace ProjectIssueTracker.api.DTOs.Role
{
    public class CreateRoleDto
    {
        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}
