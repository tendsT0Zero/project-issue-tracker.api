namespace ProjectIssueTracker.api.Models
{
    public class Issue
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Foreign Keys
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public int ReporterId { get; set; }
        public AppUser? Reporter { get; set; }
        public List<AppUser>? Assignees { get; set; }
    }
}
