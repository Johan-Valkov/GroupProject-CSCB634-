using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SentimentForum.Core.Enums;
using SentimentForum.Core.Models;
using SentimentForum.Infrastructure.Data;

namespace SentimentForum.Web.Pages.Moderation;

[Authorize(Roles = "Moderator")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IReadOnlyList<Comment> PendingComments { get; private set; } = Array.Empty<Comment>();

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        await LoadPendingCommentsAsync();
    }

    public async Task<IActionResult> OnPostApproveAsync(int id)
    {
        var comment = await _dbContext.Comments.FindAsync(id);
        if (comment is null)
        {
            return NotFound();
        }

        comment.Status = CommentStatus.Approved;
        await _dbContext.SaveChangesAsync();
        StatusMessage = "Comment approved.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRejectAsync(int id)
    {
        var comment = await _dbContext.Comments.FindAsync(id);
        if (comment is null)
        {
            return NotFound();
        }

        comment.Status = CommentStatus.Rejected;
        await _dbContext.SaveChangesAsync();
        StatusMessage = "Comment rejected.";
        return RedirectToPage();
    }

    private async Task LoadPendingCommentsAsync()
    {
        PendingComments = await _dbContext.Comments
            .Include(comment => comment.Author)
            .Where(comment => comment.Status == CommentStatus.Pending)
            .OrderBy(comment => comment.CreatedAt)
            .ToListAsync();
    }
}
