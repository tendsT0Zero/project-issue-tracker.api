using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectIssueTracker.api.Data;
using ProjectIssueTracker.api.DTOs.ProjectRole;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Services.ProjectRole
{
    public class ProjectRoleService : IProjectRoleService
    {
        private readonly AppDbContext _context;
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public ProjectRoleService(AppDbContext context, RoleManager<Role> roleManager, UserManager<AppUser> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<ProjectRoleResponseDto> AssignRoleAsync(AssignRoleDto dto, int requesterUserId)
        {
            try
            {
                if (dto.RoleName.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
                {
                    return new ProjectRoleResponseDto { IsSuccess = false, Message = "Cannot assign SuperAdmin role through this endpoint." };
                }

                if (!await HasPermissionAsync(requesterUserId, dto.ProjectId))
                {
                    return new ProjectRoleResponseDto { IsSuccess = false, Message = "You do not have permission to assign roles in this project." };
                }

                var user = await _userManager.FindByIdAsync(dto.UserId.ToString());
                if (user == null) return new ProjectRoleResponseDto { IsSuccess = false, Message = "User not found." };

                var project = await _context.Projects.FindAsync(dto.ProjectId);
                if (project == null) return new ProjectRoleResponseDto { IsSuccess = false, Message = "Project not found." };

                var role = await _roleManager.FindByNameAsync(dto.RoleName);
                if (role == null) return new ProjectRoleResponseDto { IsSuccess = false, Message = "Role not found." };

                var existingAssignment = await _context.UserProjectRoles
                    .FirstOrDefaultAsync(upr => upr.AppUserId == dto.UserId && upr.ProjectId == dto.ProjectId && upr.RoleId == role.Id);

                if (existingAssignment != null)
                {
                    return new ProjectRoleResponseDto { IsSuccess = false, Message = "User already has this role in the project." };
                }

                _context.UserProjectRoles.Add(new UserProjectRole
                {
                    AppUserId = user.Id,
                    ProjectId = project.Id,
                    RoleId = role.Id
                });

                await _context.SaveChangesAsync();
                return new ProjectRoleResponseDto { IsSuccess = true, Message = "Role assigned successfully." };
            }
            catch (Exception ex)
            {
                return new ProjectRoleResponseDto { IsSuccess = false, Message = $"An error occurred: {ex.Message}" };
            }
        }

        public async Task<ProjectRoleResponseDto> RemoveRoleAsync(int projectId, int userId, string roleName, int requesterUserId)
        {
            try
            {
                if (!await HasPermissionAsync(requesterUserId, projectId))
                {
                    return new ProjectRoleResponseDto { IsSuccess = false, Message = "You do not have permission to remove roles in this project." };
                }

                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null) return new ProjectRoleResponseDto { IsSuccess = false, Message = "Role not found." };

                var assignment = await _context.UserProjectRoles
                    .FirstOrDefaultAsync(upr => upr.AppUserId == userId && upr.ProjectId == projectId && upr.RoleId == role.Id);

                if (assignment == null)
                {
                    return new ProjectRoleResponseDto { IsSuccess = false, Message = "Role assignment not found." };
                }

                _context.UserProjectRoles.Remove(assignment);
                await _context.SaveChangesAsync();

                return new ProjectRoleResponseDto { IsSuccess = true, Message = "Role removed successfully." };
            }
            catch (Exception ex)
            {
                return new ProjectRoleResponseDto { IsSuccess = false, Message = $"An error occurred: {ex.Message}" };
            }
        }

        private async Task<bool> HasPermissionAsync(int requesterUserId, int projectId)
        {
            var requester = await _userManager.FindByIdAsync(requesterUserId.ToString());
            if (requester != null && await _userManager.IsInRoleAsync(requester, "SuperAdmin"))
            {
                return true;
            }

            var allowedRoles = new[] { "Leader", "Administrator" };
            var allowedRoleIds = await _roleManager.Roles
                .Where(r => allowedRoles.Contains(r.Name))
                .Select(r => r.Id)
                .ToListAsync();

            var hasProjectPermission = await _context.UserProjectRoles
                .AnyAsync(upr => upr.AppUserId == requesterUserId && upr.ProjectId == projectId && allowedRoleIds.Contains(upr.RoleId));

            return hasProjectPermission;
        }

        public async Task<IEnumerable<UserProjectRoleDto>> GetUsersInProjectAsync(int projectId)
        {
            var users = await _context.UserProjectRoles
                .Include(upr => upr.AppUser)
                .Include(upr => upr.Role)
                .Where(upr => upr.ProjectId == projectId)
                .Select(upr => new UserProjectRoleDto
                {
                    UserId = upr.AppUserId,
                    Username = upr.AppUser!.UserName ?? string.Empty,
                    Email = upr.AppUser.Email ?? string.Empty,
                    RoleName = upr.Role!.Name ?? string.Empty
                })
                .ToListAsync();

            return users;
        }
    }
}
