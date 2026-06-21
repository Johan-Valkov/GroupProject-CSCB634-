using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SentimentForum.Core.Models;

namespace SentimentForum.Infrastructure.Data;

/// <summary>
/// Ensures the three required roles exist in the database, and
/// seeds an initial admin account so the system is usable on first run.
/// </summary>
public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string ModeratorRole = "Moderator";
    public const string UserRole = "User";

    public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { AdminRole, ModeratorRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@sentimentforum.local";
        const string adminPassword = "Admin123!";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                DisplayName = "Administrator",
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, AdminRole);
        }
    }
}
