using Microsoft.ML.Data;

namespace SentimentForum.ML.Models;

public class CommentModerationInput
{
    [LoadColumn(0)]
    public bool IsToxic { get; set; }

    [LoadColumn(1)]
    public string Text { get; set; } = string.Empty;
}
