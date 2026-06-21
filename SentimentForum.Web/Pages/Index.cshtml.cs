using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SentimentForum.Core.Enums;
using SentimentForum.Core.Interfaces;
using SentimentForum.Core.Models;
using SentimentForum.Infrastructure.Data;

namespace SentimentForum.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ISentimentAnalysisService _sentimentAnalysisService;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(
        ApplicationDbContext dbContext,
        ISentimentAnalysisService sentimentAnalysisService,
        UserManager<ApplicationUser> userManager)
    {
        _dbContext = dbContext;
        _sentimentAnalysisService = sentimentAnalysisService;
        _userManager = userManager;
    }

    public IReadOnlyList<Comment> Comments { get; private set; } = Array.Empty<Comment>();

    [BindProperty]
    [Required(ErrorMessage = "Please enter a comment.")]
    [StringLength(2000, MinimumLength = 2)]
    public string CommentText { get; set; } = string.Empty;

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        await LoadCommentsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Challenge();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Your account is inactive and cannot submit comments.");
            await LoadCommentsAsync();
            return Page();
        }

        if (!ModelState.IsValid)
        {
            await LoadCommentsAsync();
            return Page();
        }

        var analysis = await _sentimentAnalysisService.AnalyzeAsync(CommentText);
        var status = analysis.IsToxic ? CommentStatus.Pending : CommentStatus.AutoApproved;

        var comment = new Comment
        {
            Text = CommentText.Trim(),
            AuthorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            CreatedAt = DateTime.UtcNow,
            Status = status,
            SentimentScore = analysis.Score
        };

        _dbContext.Comments.Add(comment);
        await _dbContext.SaveChangesAsync();

        StatusMessage = analysis.IsToxic
            ? "The comment was flagged by the AI model and sent to the moderator queue."
            : "The comment was approved automatically by the AI model.";

        return RedirectToPage();
    }

    private async Task LoadCommentsAsync()
    {
        Comments = await _dbContext.Comments
            .Include(comment => comment.Author)
            .Where(comment => comment.Status == CommentStatus.AutoApproved || comment.Status == CommentStatus.Approved)
            .OrderByDescending(comment => comment.CreatedAt)
            .ToListAsync();
    }
}
