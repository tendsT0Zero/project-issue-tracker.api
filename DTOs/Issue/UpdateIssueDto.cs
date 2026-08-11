using System.ComponentModel.DataAnnotations;
using ProjectIssueTracker.api.Enums;

namespace ProjectIssueTracker.api.DTOs.Issue
{
    public class UpdateIssueDto
    {
        [Required]
        public string Description { get; set; } = string.Empty;

        public IssueSeverity Severity { get; set; }
        
        public IssueStatus Status { get; set; }
        
        public string? RefLink { get; set; }

        public List<int>? AssigneeIds { get; set; }
    }
}
