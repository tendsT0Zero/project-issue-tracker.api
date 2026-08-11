using System;
using System.Collections.Generic;
using ProjectIssueTracker.api.Enums;

namespace ProjectIssueTracker.api.Models
{
    public class Issue
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? RefLink { get; set; }
        public IssueStatus Status { get; set; }
        public IssueSeverity Severity { get; set; }
        
        public int ProjectId { get; set; }
        public Project Project { get; set; }
        
        public int ReporterId { get; set; }
        public AppUser Reporter { get; set; }
        
        public List<AppUser>? Assignees { get; set; }
        public List<AppUser>? MentionedUsers { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? Updated { get; set; }
        public AppUser? UpdatedBy { get; set; }
    }
}
