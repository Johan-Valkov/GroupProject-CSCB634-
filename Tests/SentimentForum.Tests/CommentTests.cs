using SentimentForum.Core.Enums;
using SentimentForum.Core.Models;
using Xunit;

namespace SentimentForum.Tests;

public class CommentTests
{
    [Fact]
    public void NewComment_HasExpectedDefaults()
    {
        var beforeCreate = DateTime.UtcNow;

        var comment = new Comment();

        Assert.Equal(0, comment.Id);
        Assert.Equal(string.Empty, comment.Text);
        Assert.Equal(string.Empty, comment.AuthorId);
        Assert.Null(comment.Author);
        Assert.Equal(CommentStatus.Pending, comment.Status);
        Assert.Null(comment.SentimentScore);
        Assert.InRange(comment.CreatedAt, beforeCreate, DateTime.UtcNow);
    }

    [Fact]
    public void Comment_AllowsSettingCoreFields()
    {
        var createdAt = new DateTime(2026, 6, 22, 12, 0, 0, DateTimeKind.Utc);

        var comment = new Comment
        {
            Id = 10,
            Text = "Test comment",
            AuthorId = "user-1",
            CreatedAt = createdAt,
            Status = CommentStatus.AutoApproved,
            SentimentScore = 0.12f
        };

        Assert.Equal(10, comment.Id);
        Assert.Equal("Test comment", comment.Text);
        Assert.Equal("user-1", comment.AuthorId);
        Assert.Equal(createdAt, comment.CreatedAt);
        Assert.Equal(CommentStatus.AutoApproved, comment.Status);
        Assert.Equal(0.12f, comment.SentimentScore);
    }
}
