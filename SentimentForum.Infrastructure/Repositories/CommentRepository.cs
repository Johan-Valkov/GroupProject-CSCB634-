using Microsoft.EntityFrameworkCore;
using SentimentForum.Core.Enums;
using SentimentForum.Core.Interfaces;
using SentimentForum.Core.Models;
using SentimentForum.Infrastructure.Data;

namespace SentimentForum.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly ApplicationDbContext _db;

    public CommentRepository(ApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<Comment>> GetVisibleAsync() =>
        await _db.Comments
            .Where(c => c.Status == CommentStatus.Approved || c.Status == CommentStatus.AutoApproved)
            .Include(c => c.Author)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task<IReadOnlyList<Comment>> GetByStatusAsync(CommentStatus status) =>
        await _db.Comments
            .Where(c => c.Status == status)
            .Include(c => c.Author)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task<Comment?> GetByIdAsync(int id) =>
        await _db.Comments.Include(c => c.Author).FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(Comment comment)
    {
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int id, CommentStatus newStatus)
    {
        var comment = await _db.Comments.FindAsync(id);
        if (comment is null) return;
        comment.Status = newStatus;
        await _db.SaveChangesAsync();
    }
}
