using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace ProjectIssueTracker.api.Models
{
    public class AppUser : IdentityUser<int>
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string TelegramUsername { get; set; }
        public string Designation { get; set; }
        
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        
        public ICollection<UserProjectRole> UserProjectRoles { get; set; }
        public ICollection<Issue> ReportedIssues { get; set; }
    }
}
