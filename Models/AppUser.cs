using Microsoft.AspNetCore.Identity;

namespace ProjectIssueTracker.api.Models
{
    public class AppUser : IdentityUser<int>
    {
        public int EmployeeId { get; set; }
        public string TelegramUsername { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<UserProjectRole>? UserProjectRoles { get; set; }
        public ICollection<Issue>? ReportedIssues { get; set; } 
        public ICollection<Issue>? AssignedIssues { get; set; }

        // Token properties
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}
