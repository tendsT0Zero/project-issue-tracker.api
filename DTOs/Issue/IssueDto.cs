using ProjectIssueTracker.api.Enums;

namespace ProjectIssueTracker.api.DTOs.Issue
{
    public class IssueDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? RefLink { get; set; }
        public int ProjectId { get; set; }
        public int ReporterId { get; set; }
        public string ReporterName { get; set; } = string.Empty;
        public List<IssueAssigneeDto> Assignees { get; set; } = new List<IssueAssigneeDto>();
    }
}
