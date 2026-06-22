using SentimentForum.Core.Interfaces;

namespace SentimentForum.ML.Services;

/// <summary>
/// Placeholder implementation used during development before the
/// NAS-BERT model is trained. Replace with the real model-backed
/// service once the partner finishes training.
/// </summary>
public class StubSentimentAnalysisService : ISentimentAnalysisService
{
    private static readonly string[] FlagWords =
        { "stupid", "idiot", "hate", "kill", "trash", "garbage" };

    public Task<SentimentAnalysisResult> AnalyzeAsync(string text)
    {
        var lower = text.ToLowerInvariant();
        var isToxic = FlagWords.Any(w => lower.Contains(w));
        return Task.FromResult(new SentimentAnalysisResult(isToxic, isToxic ? 0.9f : 0.1f));
    }
}
