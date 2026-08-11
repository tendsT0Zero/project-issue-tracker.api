using ProjectIssueTracker.api.DTOs.Issue;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Services.Issue
{
    public interface IIssueService
    {
        Task<Models.Issue?> CreateIssueAsync(CreateIssueDto dto, int reporterUserId);
        Task<IEnumerable<IssueDto>> GetProjectIssuesAsync(int projectId, string? status, int? mentionedUserId);
        Task<bool> UpdateIssueStatusAsync(int issueId, UpdateIssueStatusDto dto, int userId);
        Task<IEnumerable<IssueHistoryDto>> GetIssueHistoryAsync(int issueId);
        Task<bool> UpdateIssueAsync(int issueId, UpdateIssueDto dto, int userId);
    }
}
