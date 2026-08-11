namespace ProjectIssueTracker.api.DTOs.Issue
{
    public class IssueAssigneeDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
