using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, Role, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<IssueHistory> IssueHistories { get; set; }
        public DbSet<UserProjectRole> UserProjectRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure the ternary relationship for UserProjectRole
            builder.Entity<UserProjectRole>()
                .HasKey(upr => new { upr.AppUserId, upr.ProjectId, upr.RoleId });

            builder.Entity<UserProjectRole>()
                .HasOne(upr => upr.AppUser)
                .WithMany(u => u.UserProjectRoles)
                .HasForeignKey(upr => upr.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserProjectRole>()
                .HasOne(upr => upr.Project)
                .WithMany(p => p.UserProjectRoles)
                .HasForeignKey(upr => upr.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserProjectRole>()
                .HasOne(upr => upr.Role)
                .WithMany(r => r.UserProjectRoles)
                .HasForeignKey(upr => upr.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.Entity<Issue>()
                .HasOne(i => i.Reporter)
                .WithMany(u => u.ReportedIssues)
                .HasForeignKey(i => i.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Issue>()
                .HasMany(i => i.Assignees)
                .WithMany()
                .UsingEntity(j => j.ToTable("IssueAssignees"));

            builder.Entity<Issue>()
                .HasMany(i => i.MentionedUsers)
                .WithMany()
                .UsingEntity(j => j.ToTable("IssueMentionedUsers"));

            builder.Entity<Issue>()
                .HasOne(i => i.UpdatedBy)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Project>()
                .HasMany(p => p.ProjectMembers)
                .WithMany()
                .UsingEntity(j => j.ToTable("ProjectMembers"));

            builder.Entity<IssueHistory>()
                .HasOne(ih => ih.Issue)
                .WithMany()
                .HasForeignKey(ih => ih.IssueId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<IssueHistory>()
                .HasOne(ih => ih.User)
                .WithMany()
                .HasForeignKey(ih => ih.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
