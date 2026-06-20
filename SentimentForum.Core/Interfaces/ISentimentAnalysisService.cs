namespace SentimentForum.Core.Interfaces;

public interface ISentimentAnalysisService
{
    Task<SentimentAnalysisResult> AnalyzeAsync(string text);
}

public record SentimentAnalysisResult(bool IsToxic, float Score);