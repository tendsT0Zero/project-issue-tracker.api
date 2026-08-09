using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectIssueTracker.api.DTOs.ProjectRole;
using ProjectIssueTracker.api.Services.ProjectRole;

namespace ProjectIssueTracker.api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectRoleController : ControllerBase
    {
        private readonly IProjectRoleService _projectRoleService;

        public ProjectRoleController(IProjectRoleService projectRoleService)
        {
            _projectRoleService = projectRoleService;
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _projectRoleService.AssignRoleAsync(dto);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveRole([FromQuery] int projectId, [FromQuery] int userId, [FromQuery] string roleName)
        {
            if (projectId <= 0 || userId <= 0 || string.IsNullOrWhiteSpace(roleName))
            {
                return BadRequest("Invalid parameters.");
            }

            var result = await _projectRoleService.RemoveRoleAsync(projectId, userId, roleName);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{projectId}/users")]
        public async Task<IActionResult> GetUsersInProject(int projectId)
        {
            var result = await _projectRoleService.GetUsersInProjectAsync(projectId);
            return Ok(result);
        }
    }
}
