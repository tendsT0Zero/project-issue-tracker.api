using System;

namespace ProjectIssueTracker.api.DTOs.Issue
{
    public class IssueHistoryDto
    {
        public int Id { get; set; }
        public int IssueId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string UserUserName { get; set; } = string.Empty;
    }
}
