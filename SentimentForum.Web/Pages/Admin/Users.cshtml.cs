using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SentimentForum.Core.Models;

namespace SentimentForum.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class UsersModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersModel(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public IReadOnlyList<UserRow> Users { get; private set; } = Array.Empty<UserRow>();

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        await LoadUsersAsync();
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (user.UserName == User.Identity?.Name)
        {
            StatusMessage = "You cannot deactivate your own administrator account.";
            return RedirectToPage();
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);
        StatusMessage = user.IsActive ? "User activated." : "User deactivated.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleModeratorAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await _userManager.IsInRoleAsync(user, "Moderator"))
        {
            await _userManager.RemoveFromRoleAsync(user, "Moderator");
            StatusMessage = "Moderator rights removed.";
        }
        else
        {
            await _userManager.AddToRoleAsync(user, "Moderator");
            StatusMessage = "Moderator rights granted.";
        }

        return RedirectToPage();
    }

    private async Task LoadUsersAsync()
    {
        var users = _userManager.Users.OrderBy(user => user.Email).ToList();
        var rows = new List<UserRow>();

        foreach (var user in users)
        {
            rows.Add(new UserRow(
                user.Id,
                user.Email ?? user.UserName ?? string.Empty,
                user.DisplayName ?? string.Empty,
                user.IsActive,
                await _userManager.IsInRoleAsync(user, "Admin"),
                await _userManager.IsInRoleAsync(user, "Moderator")));
        }

        Users = rows;
    }

    public record UserRow(
        string Id,
        string Email,
        string DisplayName,
        bool IsActive,
        bool IsAdmin,
        bool IsModerator);
}
