using SentimentForum.Core.Enums;
using SentimentForum.Core.Models;

namespace SentimentForum.Core.Interfaces;

public interface ICommentRepository
{
    Task<IReadOnlyList<Comment>> GetVisibleAsync();
    Task<IReadOnlyList<Comment>> GetByStatusAsync(CommentStatus status);
    Task<Comment?> GetByIdAsync(int id);
    Task AddAsync(Comment comment);
    Task UpdateStatusAsync(int id, CommentStatus newStatus);
}