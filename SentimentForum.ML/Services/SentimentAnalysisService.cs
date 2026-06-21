using Microsoft.ML;
using SentimentForum.Core.Interfaces;
using SentimentForum.ML.Models;

namespace SentimentForum.ML.Services;

/// <summary>
/// Uses an ML.NET model for comment moderation when a trained model file is available.
/// A small rule-based fallback is kept only so the demo site remains usable before
/// the final Model Builder ZIP is generated.
/// </summary>
public sealed class SentimentAnalysisService : ISentimentAnalysisService
{
    private const string ModelFileName = "CommentModeration.zip";

    private readonly Lazy<PredictionEngine<CommentModerationInput, CommentModerationOutput>?> _predictionEngine;

    public SentimentAnalysisService()
    {
        _predictionEngine = new Lazy<PredictionEngine<CommentModerationInput, CommentModerationOutput>?>(TryCreatePredictionEngine);
    }

    public Task<SentimentAnalysisResult> AnalyzeAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Task.FromResult(new SentimentAnalysisResult(false, 0.0f));
        }

        var normalizedText = text.Trim();
        var engine = _predictionEngine.Value;

        if (engine is not null)
        {
            try
            {
                var prediction = engine.Predict(new CommentModerationInput { Text = normalizedText });
                var score = prediction.Score is { Length: > 0 } ? prediction.Score.Max() : 0.5f;
                return Task.FromResult(new SentimentAnalysisResult(prediction.IsToxic, score));
            }
            catch
            {
                // If the model schema is different during development, the fallback keeps the forum usable.
            }
        }

        return Task.FromResult(AnalyzeWithFallback(normalizedText));
    }

    private static PredictionEngine<CommentModerationInput, CommentModerationOutput>? TryCreatePredictionEngine()
    {
        var modelPath = FindModelPath();
        if (modelPath is null)
        {
            return null;
        }

        var mlContext = new MLContext(seed: 1);
        var model = mlContext.Model.Load(modelPath, out _);
        return mlContext.Model.CreatePredictionEngine<CommentModerationInput, CommentModerationOutput>(model);
    }

    private static string? FindModelPath()
    {
        var candidates = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "MLModels", ModelFileName),
            Path.Combine(AppContext.BaseDirectory, "MLModels", ModelFileName),
            Path.Combine(Directory.GetCurrentDirectory(), "SentimentForum.ML", "Training", ModelFileName)
        };

        return candidates.FirstOrDefault(File.Exists);
    }

    private static SentimentAnalysisResult AnalyzeWithFallback(string text)
    {
        var lowered = text.ToLowerInvariant();
        var toxicWords = new[]
        {
            "идиот", "тъпак", "глупак", "простак", "боклук", "млъкни", "ненормалник",
            "дурак", "тупой", "заткнись", "сука", "хуй", "мразя те",
            "idiot", "stupid", "moron", "trash", "shut up", "fuck", "shit"
        };

        var matches = toxicWords.Count(word => lowered.Contains(word, StringComparison.OrdinalIgnoreCase));
        var isToxic = matches > 0;
        var score = isToxic ? Math.Min(0.95f, 0.55f + matches * 0.2f) : 0.08f;

        return new SentimentAnalysisResult(isToxic, score);
    }
}
