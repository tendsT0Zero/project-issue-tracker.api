namespace ProjectIssueTracker.api.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<UserProjectRole>? UserProjectRoles { get; set; } = new List<UserProjectRole>();
        public ICollection<Issue>? Issues { get; set; } = new List<Issue>();
    }
}
