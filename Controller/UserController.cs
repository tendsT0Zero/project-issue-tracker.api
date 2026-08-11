using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectIssueTracker.api.DTOs.Project;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public UserController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("all-members")]
        public async Task<IActionResult> GetAllMembers()
        {
            // Get all users except those in the SuperAdmin role
            var superAdmins = await _userManager.GetUsersInRoleAsync("SuperAdmin");
            var superAdminIds = superAdmins.Select(sa => sa.Id).ToList();

            var members = await _userManager.Users
                .Where(u => !superAdminIds.Contains(u.Id))
                .Select(u => new ProjectMemberDto
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    FullName = u.FullName ?? string.Empty,
                    Role = "Member" // Or whatever makes sense globally
                })
                .ToListAsync();

            return Ok(members);
        }
    }
}
