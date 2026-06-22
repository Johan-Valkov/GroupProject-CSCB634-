using SentimentForum.Core.Models;
using Xunit;

namespace SentimentForum.Tests;

public class ApplicationUserTests
{
    [Fact]
    public void NewApplicationUser_IsActiveByDefault()
    {
        var user = new ApplicationUser();

        Assert.True(user.IsActive);
        Assert.Null(user.DisplayName);
    }

    [Fact]
    public void ApplicationUser_AllowsDisplayNameAndActivationState()
    {
        var user = new ApplicationUser
        {
            Email = "user@example.com",
            UserName = "user@example.com",
            DisplayName = "Forum User",
            IsActive = false
        };

        Assert.Equal("user@example.com", user.Email);
        Assert.Equal("user@example.com", user.UserName);
        Assert.Equal("Forum User", user.DisplayName);
        Assert.False(user.IsActive);
    }
}
