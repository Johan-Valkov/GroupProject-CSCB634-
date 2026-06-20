using SentimentForum.Core.Enums;

namespace SentimentForum.Core.Models;

public class Comment
{
    public int Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public string AuthorId { get; set; } = string.Empty;

    public ApplicationUser? Author { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public CommentStatus Status { get; set; } = CommentStatus.Pending;

    public float? SentimentScore { get; set; }
}