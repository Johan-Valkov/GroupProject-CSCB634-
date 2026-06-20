using Microsoft.AspNetCore.Identity;

namespace SentimentForum.Core.Models;

/// <summary>
/// Application user. Extends the ASP.NET Core Identity user with
/// forum-specific fields like account activation status.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Whether the user can log in. Admins can deactivate users
    /// without deleting their accounts or their comment history.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display name shown on comments. Defaults to UserName.
    /// </summary>
    public string? DisplayName { get; set; }
}