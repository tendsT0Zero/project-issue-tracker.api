using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectIssueTracker.api.Data;
using ProjectIssueTracker.api.DTOs.Project;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Services.Project
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;
        private readonly RoleManager<Role> _roleManager;

        public ProjectService(AppDbContext context, RoleManager<Role> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
        }

        public async Task<Models.Project?> CreateProjectAsync(CreateProjectDto dto, int creatorUserId)
        {
            var project = new Models.Project
            {
                Title = dto.Name,
                Description = dto.Description
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync(); // Save to get the ProjectId

            var leaderRole = await _roleManager.FindByNameAsync("Leader");
            if (leaderRole != null)
            {
                _context.UserProjectRoles.Add(new UserProjectRole
                {
                    AppUserId = creatorUserId,
                    ProjectId = project.Id,
                    RoleId = leaderRole.Id
                });

                await _context.SaveChangesAsync();
            }

            return project;
        }

        public async Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(int userId, string roleFilter)
        {
            var query = _context.UserProjectRoles
                .Include(upr => upr.Project)
                .Include(upr => upr.Role)
                .Where(upr => upr.AppUserId == userId);

            if (roleFilter.Equals("managing", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(upr => upr.Role!.Name == "Leader" || upr.Role.Name == "Administrator");
            }
            else if (roleFilter.Equals("working", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(upr => upr.Role!.Name == "Leader" || upr.Role.Name == "Administrator" || upr.Role.Name == "Member");
            }

            var projects = await query.Select(upr => new ProjectDto
            {
                Id = upr.Project!.Id,
                Title = upr.Project.Title,
                Description = upr.Project.Description,
                UserRole = upr.Role!.Name ?? string.Empty
            }).ToListAsync();

            return projects;
        }

        public async Task<IEnumerable<ProjectMemberDto>> GetProjectMembersAsync(int projectId)
        {
            return await _context.UserProjectRoles
                .Include(upr => upr.AppUser)
                .Include(upr => upr.Role)
                .Where(upr => upr.ProjectId == projectId)
                .Select(upr => new ProjectMemberDto
                {
                    Id = upr.AppUser!.Id,
                    UserName = upr.AppUser.UserName ?? string.Empty,
                    FullName = upr.AppUser.FullName ?? string.Empty,
                    Role = upr.Role!.Name ?? string.Empty
                })
                .ToListAsync();
        }
    }
}
