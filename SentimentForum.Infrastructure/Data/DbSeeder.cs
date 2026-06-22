using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SentimentForum.Core.Models;

namespace SentimentForum.Infrastructure.Data;

/// <summary>
/// Ensures the required roles and demo users exist in the database.
/// The seeded accounts make the project easy to demonstrate during defense.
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
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUserAsync(userManager, "admin@sentimentforum.local", "Admin123!", "Administrator", AdminRole);
        await EnsureUserAsync(userManager, "moderator@sentimentforum.local", "Moderator123!", "Moderator", ModeratorRole);
        await EnsureUserAsync(userManager, "user@sentimentforum.local", "User123!", "Forum User", UserRole);
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string displayName,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = displayName,
                IsActive = true
            };

            await userManager.CreateAsync(user, password);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
