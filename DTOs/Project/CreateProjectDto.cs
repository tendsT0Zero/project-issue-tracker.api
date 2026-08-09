using System.ComponentModel.DataAnnotations;

namespace ProjectIssueTracker.api.DTOs.Project
{
    public class CreateProjectDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
