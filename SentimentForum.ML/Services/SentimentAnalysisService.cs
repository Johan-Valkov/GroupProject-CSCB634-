using Microsoft.ML;
using SentimentForum.Core.Interfaces;
using SentimentForum.ML.Models;

namespace SentimentForum.ML.Services;

/// <summary>
/// Uses only the trained ML.NET text classification model for comment moderation.
/// There is no hardcoded offensive keyword list here: the decision comes from the model.
/// If the model cannot be loaded, the service fails safely and sends the comment to moderation.
/// </summary>
public sealed class SentimentAnalysisService : ISentimentAnalysisService
{
    private const string CopiedModelFileName = "CommentModeration.zip";
    private const string ModelBuilderFileName = "MLModel.mlnet";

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

        if (engine is null)
        {
            // Safe behavior: if the model is unavailable, do not publish automatically.
            return Task.FromResult(new SentimentAnalysisResult(true, 1.0f));
        }

        try
        {
            var prediction = engine.Predict(new CommentModerationInput { Text = normalizedText });
            var scores = prediction.Score ?? Array.Empty<float>();
            var nonToxicScore = scores.Length > 0 ? scores[0] : 0.0f;
            var toxicScore = scores.Length > 1 ? scores[1] : 0.0f;
            var result = new SentimentAnalysisResult(prediction.IsToxic, toxicScore);

            WritePredictionDiagnostic(normalizedText, prediction, nonToxicScore, toxicScore, result);

            return Task.FromResult(result);
        }
        catch
        {
            // Safe behavior: if prediction fails, send to moderation instead of publishing.
            return Task.FromResult(new SentimentAnalysisResult(true, 1.0f));
        }
    }

    private static void WritePredictionDiagnostic(
        string inputText,
        CommentModerationOutput prediction,
        float nonToxicScore,
        float toxicScore,
        SentimentAnalysisResult result)
    {
        try
        {
            var logPath = Path.Combine(Directory.GetCurrentDirectory(), "ml-diagnostics.log");
            var lines = new[]
            {
                $"DateTime: {DateTime.Now:O}",
                $"Input text: {inputText}",
                $"PredictedLabel/IsToxic: {prediction.IsToxic}",
                $"NonToxicScore: {nonToxicScore:0.000000}",
                $"ToxicScore: {toxicScore:0.000000}",
                $"Final SentimentAnalysisResult.IsToxic: {result.IsToxic}",
                $"Final stored Score: {result.Score:0.000000}",
                string.Empty
            };

            File.AppendAllLines(logPath, lines);
        }
        catch
        {
            // Diagnostic logging must not affect moderation decisions.
        }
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
            Path.Combine(Directory.GetCurrentDirectory(), "MLModels", CopiedModelFileName),
            Path.Combine(AppContext.BaseDirectory, "MLModels", CopiedModelFileName),
            Path.Combine(Directory.GetCurrentDirectory(), "SentimentForum.ML", "Training", CopiedModelFileName),
            Path.Combine(Directory.GetCurrentDirectory(), ModelBuilderFileName),
            Path.Combine(AppContext.BaseDirectory, ModelBuilderFileName),
            Path.Combine(Directory.GetCurrentDirectory(), "SentimentForum.Web", ModelBuilderFileName),
            Path.Combine(Directory.GetCurrentDirectory(), "SentimentForum.Web", "MLModels", CopiedModelFileName)
        };

        return candidates.FirstOrDefault(File.Exists);
    }
}
