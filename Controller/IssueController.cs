using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectIssueTracker.api.DTOs.Issue;
using ProjectIssueTracker.api.Services.Issue;

namespace ProjectIssueTracker.api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IssueController : ControllerBase
    {
        private readonly IIssueService _issueService;

        public IssueController(IIssueService issueService)
        {
            _issueService = issueService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateIssue([FromBody] CreateIssueDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            try
            {
                var issue = await _issueService.CreateIssueAsync(dto, userId);
                if (issue == null)
                {
                    return BadRequest("Failed to create issue. Project may not exist.");
                }

                return Ok(new { Message = "Issue created successfully.", IssueId = issue.Id });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetProjectIssues(int projectId, [FromQuery] string? status, [FromQuery] int? mentionedUserId)
        {
            if (projectId <= 0)
            {
                return BadRequest("Invalid project ID.");
            }

            try
            {
                var issues = await _issueService.GetProjectIssuesAsync(projectId, status, mentionedUserId);
                return Ok(issues);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("project/{projectId}/my-issues")]
        public async Task<IActionResult> GetMyProjectIssues(int projectId, [FromQuery] string? status)
        {
            if (projectId <= 0) return BadRequest("Invalid project ID.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            try
            {
                var issues = await _issueService.GetProjectIssuesAsync(projectId, status, userId);
                return Ok(issues);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpPut("{issueId}/status")]
        public async Task<IActionResult> UpdateIssueStatus(int issueId, [FromBody] UpdateIssueStatusDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            try
            {
                var result = await _issueService.UpdateIssueStatusAsync(issueId, dto, userId);
                if (!result) return NotFound("Issue not found.");

                return Ok(new { Message = "Issue status updated successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpPut("{issueId}")]
        public async Task<IActionResult> UpdateIssue(int issueId, [FromBody] UpdateIssueDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            try
            {
                var result = await _issueService.UpdateIssueAsync(issueId, dto, userId);
                if (!result) return NotFound("Issue not found.");

                return Ok(new { Message = "Issue updated successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("{issueId}/history")]
        public async Task<IActionResult> GetIssueHistory(int issueId)
        {
            if (issueId <= 0) return BadRequest("Invalid issue ID.");

            try
            {
                var history = await _issueService.GetIssueHistoryAsync(issueId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("statuses")]
        [AllowAnonymous]
        public IActionResult GetStatuses()
        {
            var statuses = Enum.GetNames(typeof(Enums.IssueStatus)).ToList();
            return Ok(statuses);
        }

        [HttpGet("severities")]
        [AllowAnonymous]
        public IActionResult GetSeverities()
        {
            var severities = Enum.GetNames(typeof(Enums.IssueSeverity)).ToList();
            return Ok(severities);
        }
    }
}
