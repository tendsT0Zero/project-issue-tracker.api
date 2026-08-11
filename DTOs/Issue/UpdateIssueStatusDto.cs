using System.ComponentModel.DataAnnotations;
using ProjectIssueTracker.api.Enums;

namespace ProjectIssueTracker.api.DTOs.Issue
{
    public class UpdateIssueStatusDto
    {
        [Required]
        public IssueStatus Status { get; set; }
    }
}
