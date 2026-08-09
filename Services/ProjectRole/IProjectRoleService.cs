using ProjectIssueTracker.api.DTOs.ProjectRole;

namespace ProjectIssueTracker.api.Services.ProjectRole
{
    public interface IProjectRoleService
    {
        Task<ProjectRoleResponseDto> AssignRoleAsync(AssignRoleDto dto, int requesterUserId);
        Task<ProjectRoleResponseDto> RemoveRoleAsync(int projectId, int userId, string roleName, int requesterUserId);
        Task<IEnumerable<UserProjectRoleDto>> GetUsersInProjectAsync(int projectId);
    }
}
