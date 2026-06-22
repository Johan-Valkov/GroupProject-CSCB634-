using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SentimentForum.Core.Enums;
using SentimentForum.Core.Interfaces;
using SentimentForum.Core.Models;

namespace SentimentForum.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ICommentRepository _comments;
    private readonly ISentimentAnalysisService _sentiment;
    private readonly UserManager<ApplicationUser> _users;

    public IndexModel(
        ICommentRepository comments,
        ISentimentAnalysisService sentiment,
        UserManager<ApplicationUser> users)
    {
        _comments = comments;
        _sentiment = sentiment;
        _users = users;
    }

    public IReadOnlyList<Comment> Comments { get; private set; } = Array.Empty<Comment>();

    [BindProperty]
    [Required(ErrorMessage = "Please enter a comment.")]
    [StringLength(2000, MinimumLength = 1)]
    public string NewCommentText { get; set; } = string.Empty;

    public string? FeedbackMessage { get; set; }

    public async Task OnGetAsync()
    {
        Comments = await _comments.GetVisibleAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Comments = await _comments.GetVisibleAsync();
            return Page();
        }

        var userId = _users.GetUserId(User);
        if (userId is null)
            return RedirectToPage("/Account/Login", new { area = "Identity" });

        var analysis = await _sentiment.AnalyzeAsync(NewCommentText);

        await _comments.AddAsync(new Comment
        {
            Text = NewCommentText,
            AuthorId = userId,
            CreatedAt = DateTime.UtcNow,
            Status = analysis.IsToxic ? CommentStatus.Pending : CommentStatus.AutoApproved,
            SentimentScore = analysis.Score
        });

        FeedbackMessage = analysis.IsToxic
            ? "Your comment was flagged and is awaiting moderator review."
            : "Comment posted!";

        Comments = await _comments.GetVisibleAsync();
        NewCommentText = string.Empty;
        ModelState.Clear();
        return Page();
    }
}
