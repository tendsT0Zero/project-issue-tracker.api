using ProjectIssueTracker.api.DTOs.Project;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Services.Project
{
    public interface IProjectService
    {
        Task<Models.Project?> CreateProjectAsync(CreateProjectDto dto, int creatorUserId);
        Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(int userId, string roleFilter);
        Task<IEnumerable<ProjectMemberDto>> GetProjectMembersAsync(int projectId);
    }
}
