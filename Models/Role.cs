using Microsoft.AspNetCore.Identity;

namespace ProjectIssueTracker.api.Models
{
    public class Role : IdentityRole<int>
    {
        // Navigation properties
        public ICollection<UserProjectRole>? UserProjectRoles { get; set; }
    }
}
