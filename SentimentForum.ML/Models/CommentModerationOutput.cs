using Microsoft.ML.Data;

namespace SentimentForum.ML.Models;

public class CommentModerationOutput
{
    [ColumnName("PredictedLabel")]
    public bool IsToxic { get; set; }

    public float[]? Score { get; set; }
}
