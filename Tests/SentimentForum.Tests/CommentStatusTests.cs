using SentimentForum.Core.Enums;
using Xunit;

namespace SentimentForum.Tests;

public class CommentStatusTests
{
    [Fact]
    public void CommentStatus_HasExpectedValues()
    {
        Assert.Equal(0, (int)CommentStatus.Pending);
        Assert.Equal(1, (int)CommentStatus.AutoApproved);
        Assert.Equal(2, (int)CommentStatus.Approved);
        Assert.Equal(3, (int)CommentStatus.Rejected);
    }
}
