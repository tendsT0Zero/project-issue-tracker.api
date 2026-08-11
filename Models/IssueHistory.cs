using System;

namespace ProjectIssueTracker.api.Models
{
    public class IssueHistory
    {
        public int Id { get; set; }
        
        public int IssueId { get; set; }
        public Issue? Issue { get; set; }

        public int UserId { get; set; }
        public AppUser? User { get; set; }

        public string Action { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
