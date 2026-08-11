using Microsoft.EntityFrameworkCore;
using ProjectIssueTracker.api.Data;
using ProjectIssueTracker.api.DTOs.Issue;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Services.Issue
{
    public class IssueService : IIssueService
    {
        private readonly AppDbContext _context;

        public IssueService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Models.Issue?> CreateIssueAsync(CreateIssueDto dto, int reporterUserId)
        {
            // 1. Check if the reporter is part of the project
            var isReporterInProject = await _context.UserProjectRoles
                .AnyAsync(upr => upr.ProjectId == dto.ProjectId && upr.AppUserId == reporterUserId);

            if (!isReporterInProject)
            {
                throw new UnauthorizedAccessException("You must be a member of the project to create an issue.");
            }

            var project = await _context.Projects.FindAsync(dto.ProjectId);
            if (project == null) return null;

            var newIssue = new Models.Issue
            {
                Title = dto.Title,
                Description = dto.Description,
                Severity = dto.Severity,
                RefLink = dto.RefLink,
                ProjectId = dto.ProjectId,
                ReporterId = reporterUserId,
                Assignees = new List<AppUser>()
            };

            // 2. Validate and add assignees
            if (dto.AssigneeIds != null && dto.AssigneeIds.Any())
            {
                var validAssigneeIds = await _context.UserProjectRoles
                    .Where(upr => upr.ProjectId == dto.ProjectId && dto.AssigneeIds.Contains(upr.AppUserId))
                    .Select(upr => upr.AppUserId)
                    .Distinct()
                    .ToListAsync();

                var assignees = await _context.Users
                    .Where(u => validAssigneeIds.Contains(u.Id))
                    .ToListAsync();

                newIssue.Assignees.AddRange(assignees);
            }

            _context.Issues.Add(newIssue);
            await _context.SaveChangesAsync();

            // Log history
            var history = new IssueHistory
            {
                IssueId = newIssue.Id,
                UserId = reporterUserId,
                Action = "Created Issue"
            };
            _context.IssueHistories.Add(history);
            await _context.SaveChangesAsync();

            return newIssue;
        }

        public async Task<IEnumerable<IssueDto>> GetProjectIssuesAsync(int projectId, string? status, int? mentionedUserId)
        {
            var query = _context.Issues
                .Include(i => i.Reporter)
                .Include(i => i.Assignees)
                .Where(i => i.ProjectId == projectId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (Enum.TryParse<Enums.IssueStatus>(status, true, out var parsedStatus))
                {
                    query = query.Where(i => i.Status == parsedStatus);
                }
            }

            if (mentionedUserId.HasValue)
            {
                query = query.Where(i => i.Assignees!.Any(a => a.Id == mentionedUserId.Value));
            }

            var issues = await query.Select(i => new IssueDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Severity = i.Severity.ToString(),
                Status = i.Status.ToString(),
                RefLink = i.RefLink,
                ProjectId = i.ProjectId,
                ReporterId = i.ReporterId,
                ReporterName = i.Reporter!.UserName ?? string.Empty,
                Assignees = i.Assignees != null ? i.Assignees.Select(a => new IssueAssigneeDto
                {
                    Id = a.Id,
                    UserName = a.UserName ?? string.Empty,
                    FullName = a.FullName ?? string.Empty
                }).ToList() : new List<IssueAssigneeDto>()
            }).ToListAsync();

            return issues;
        }

        public async Task<bool> UpdateIssueStatusAsync(int issueId, UpdateIssueStatusDto dto, int userId)
        {
            var issue = await _context.Issues.FindAsync(issueId);
            if (issue == null) return false;

            var isUserInProject = await _context.UserProjectRoles
                .AnyAsync(upr => upr.ProjectId == issue.ProjectId && upr.AppUserId == userId);

            if (!isUserInProject)
            {
                throw new UnauthorizedAccessException("You must be a member of the project to update an issue.");
            }

            var oldStatus = issue.Status.ToString();
            var newStatus = dto.Status.ToString();

            if (oldStatus != newStatus)
            {
                issue.Status = dto.Status;

                // Log history
                var history = new IssueHistory
                {
                    IssueId = issue.Id,
                    UserId = userId,
                    Action = "Updated Status",
                    OldValue = oldStatus,
                    NewValue = newStatus
                };
                _context.IssueHistories.Add(history);

                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<IEnumerable<IssueHistoryDto>> GetIssueHistoryAsync(int issueId)
        {
            var history = await _context.IssueHistories
                .Include(h => h.User)
                .Where(h => h.IssueId == issueId)
                .OrderByDescending(h => h.CreatedAt)
                .Select(h => new IssueHistoryDto
                {
                    Id = h.Id,
                    IssueId = h.IssueId,
                    Action = h.Action,
                    OldValue = h.OldValue,
                    NewValue = h.NewValue,
                    CreatedAt = h.CreatedAt,
                    UserFullName = h.User!.FullName ?? string.Empty,
                    UserUserName = h.User!.UserName ?? string.Empty
                })
                .ToListAsync();

            return history;
        }

        public async Task<bool> UpdateIssueAsync(int issueId, UpdateIssueDto dto, int userId)
        {
            var issue = await _context.Issues
                .Include(i => i.Assignees)
                .FirstOrDefaultAsync(i => i.Id == issueId);
            
            if (issue == null) return false;

            var isUserInProject = await _context.UserProjectRoles
                .AnyAsync(upr => upr.ProjectId == issue.ProjectId && upr.AppUserId == userId);

            if (!isUserInProject)
            {
                throw new UnauthorizedAccessException("You must be a member of the project to update an issue.");
            }

            var hasChanges = false;
            var histories = new List<IssueHistory>();

            if (issue.Description != dto.Description)
            {
                histories.Add(new IssueHistory { IssueId = issueId, UserId = userId, Action = "Updated Description", OldValue = issue.Description, NewValue = dto.Description });
                issue.Description = dto.Description;
                hasChanges = true;
            }

            if (issue.Severity != dto.Severity)
            {
                histories.Add(new IssueHistory { IssueId = issueId, UserId = userId, Action = "Updated Severity", OldValue = issue.Severity.ToString(), NewValue = dto.Severity.ToString() });
                issue.Severity = dto.Severity;
                hasChanges = true;
            }

            if (issue.Status != dto.Status)
            {
                histories.Add(new IssueHistory { IssueId = issueId, UserId = userId, Action = "Updated Status", OldValue = issue.Status.ToString(), NewValue = dto.Status.ToString() });
                issue.Status = dto.Status;
                hasChanges = true;
            }

            if (issue.RefLink != dto.RefLink)
            {
                histories.Add(new IssueHistory { IssueId = issueId, UserId = userId, Action = "Updated RefLink", OldValue = issue.RefLink, NewValue = dto.RefLink });
                issue.RefLink = dto.RefLink;
                hasChanges = true;
            }

            // Handle assignees
            if (dto.AssigneeIds != null)
            {
                var existingAssigneeIds = issue.Assignees?.Select(a => a.Id).ToList() ?? new List<int>();
                var addedAssignees = dto.AssigneeIds.Except(existingAssigneeIds).ToList();
                var removedAssignees = existingAssigneeIds.Except(dto.AssigneeIds).ToList();

                if (addedAssignees.Any() || removedAssignees.Any())
                {
                    var validAssigneeIds = await _context.UserProjectRoles
                        .Where(upr => upr.ProjectId == issue.ProjectId && dto.AssigneeIds.Contains(upr.AppUserId))
                        .Select(upr => upr.AppUserId)
                        .Distinct()
                        .ToListAsync();

                    var assignees = await _context.Users
                        .Where(u => validAssigneeIds.Contains(u.Id))
                        .ToListAsync();

                    issue.Assignees = assignees;

                    if (addedAssignees.Any())
                        histories.Add(new IssueHistory { IssueId = issueId, UserId = userId, Action = "Added Assignees", NewValue = string.Join(",", addedAssignees) });
                    
                    if (removedAssignees.Any())
                        histories.Add(new IssueHistory { IssueId = issueId, UserId = userId, Action = "Removed Assignees", OldValue = string.Join(",", removedAssignees) });

                    hasChanges = true;
                }
            }

            if (hasChanges)
            {
                issue.Updated = DateTime.UtcNow;
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                   // issue.UpdatedBy = user;  Wait, setting UpdatedBy might not work smoothly if we just pass user id, but using just the id or the entity is fine. Let's just avoid setting the entity directly if it causes tracking issues. Let's do `issue.UpdatedBy = user;`
                   issue.UpdatedBy = user;
                }
                _context.IssueHistories.AddRange(histories);
                await _context.SaveChangesAsync();
            }

            return true;
        }
    }
}
