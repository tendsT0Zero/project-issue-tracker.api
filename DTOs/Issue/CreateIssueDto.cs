using System.ComponentModel.DataAnnotations;
using ProjectIssueTracker.api.Enums;

namespace ProjectIssueTracker.api.DTOs.Issue
{
    public class CreateIssueDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public IssueSeverity Severity { get; set; } = IssueSeverity.Medium;
        
        public string? RefLink { get; set; }

        [Required]
        public int ProjectId { get; set; }

        public List<int>? AssigneeIds { get; set; }
    }
}
