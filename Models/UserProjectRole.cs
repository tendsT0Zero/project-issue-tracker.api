namespace ProjectIssueTracker.api.Models
{
    public class UserProjectRole
    {
        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public int RoleId { get; set; }
        public Role? Role { get; set; }
    }
}
