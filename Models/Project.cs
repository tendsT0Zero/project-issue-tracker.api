using System.Collections.Generic;

namespace ProjectIssueTracker.api.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public List<AppUser>? ProjectMembers { get; set; } = new List<AppUser>();
        public ICollection<UserProjectRole> UserProjectRoles { get; set; }
    }
}
