namespace ProjectIssueTracker.api.DTOs.Project
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
    }
}
