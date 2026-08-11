using Microsoft.AspNetCore.Identity;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Data
{
    public static class DataSeeder
    {
        public static async Task SeedRolesAndSuperAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

            string[] defaultRoles = { "SuperAdmin", "Leader", "Administrator", "Member" };

            foreach (var roleName in defaultRoles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new Role { Name = roleName });
                }
            }

            string superAdminRoleName = "SuperAdmin";

            string superAdminEmail = "superadmin@system.com";
            var superAdminUser = await userManager.FindByEmailAsync(superAdminEmail);

            if (superAdminUser == null)
            {
                superAdminUser = new AppUser
                {
                    UserName = "superadmin",
                    FullName = "System Super Admin",
                    Email = superAdminEmail,
                    EmployeeId = 1,
                    TelegramUsername = "superadmin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(superAdminUser, "SuperAdmin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdminUser, superAdminRoleName);
                }
            }
            else
            {
                if (!await userManager.IsInRoleAsync(superAdminUser, superAdminRoleName))
                {
                    await userManager.AddToRoleAsync(superAdminUser, superAdminRoleName);
                }
            }
        }
    }
}
