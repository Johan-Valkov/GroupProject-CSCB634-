using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SentimentForum.Core.Models;
using SentimentForum.Infrastructure.Data;

namespace SentimentForum.Web.Pages.Admin;

[Authorize(Roles = DbSeeder.AdminRole)]
public class UsersModel : PageModel
{
    private readonly UserManager<ApplicationUser> _users;

    public UsersModel(UserManager<ApplicationUser> users) => _users = users;

    public List<UserRow> Users { get; private set; } = new();

    public class UserRow
    {
        public string Id { get; set; } = "";
        public string Email { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public bool IsActive { get; set; }
        public bool IsModerator { get; set; }
        public bool IsAdmin { get; set; }
    }

    public async Task OnGetAsync()
    {
        foreach (var u in _users.Users.ToList())
        {
            var roles = await _users.GetRolesAsync(u);
            Users.Add(new UserRow
            {
                Id = u.Id,
                Email = u.Email ?? "",
                DisplayName = u.DisplayName ?? "",
                IsActive = u.IsActive,
                IsModerator = roles.Contains(DbSeeder.ModeratorRole),
                IsAdmin = roles.Contains(DbSeeder.AdminRole)
            });
        }
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return RedirectToPage();

        // Safety: an admin cannot deactivate themselves
        if (user.UserName == User.Identity?.Name) return RedirectToPage();

        user.IsActive = !user.IsActive;
        await _users.UpdateAsync(user);

        // Use built-in lockout to actually block sign-in
        await _users.SetLockoutEndDateAsync(
            user,
            user.IsActive ? null : DateTimeOffset.UtcNow.AddYears(100));

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleModeratorAsync(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return RedirectToPage();

        if (await _users.IsInRoleAsync(user, DbSeeder.ModeratorRole))
            await _users.RemoveFromRoleAsync(user, DbSeeder.ModeratorRole);
        else
            await _users.AddToRoleAsync(user, DbSeeder.ModeratorRole);

        return RedirectToPage();
    }
}
