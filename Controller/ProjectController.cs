using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectIssueTracker.api.DTOs.Project;
using ProjectIssueTracker.api.Services.Project;

namespace ProjectIssueTracker.api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized("User ID not found in token.");
            }

            var project = await _projectService.CreateProjectAsync(dto, userId);
            
            if (project == null)
            {
                return BadRequest("Failed to create project.");
            }

            return Ok(new { Message = "Project created successfully and you have been assigned as the Leader.", ProjectId = project.Id });
        }

        [HttpGet]
        public async Task<IActionResult> GetUserProjects([FromQuery] string filter = "working")
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized("User ID not found in token.");
            }

            var projects = await _projectService.GetUserProjectsAsync(userId, filter);
            return Ok(projects);
        }

        [HttpGet("{projectId}/members")]
        public async Task<IActionResult> GetProjectMembers(int projectId)
        {
            if (projectId <= 0) return BadRequest("Invalid project ID.");

            var members = await _projectService.GetProjectMembersAsync(projectId);
            return Ok(members);
        }
    }
}
