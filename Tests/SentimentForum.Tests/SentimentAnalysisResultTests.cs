using SentimentForum.Core.Interfaces;
using Xunit;

namespace SentimentForum.Tests;

public class SentimentAnalysisResultTests
{
    [Fact]
    public void SentimentAnalysisResult_StoresValues()
    {
        var result = new SentimentAnalysisResult(IsToxic: true, Score: 0.87f);

        Assert.True(result.IsToxic);
        Assert.Equal(0.87f, result.Score);
    }

    [Fact]
    public void SentimentAnalysisResult_SupportsValueEquality()
    {
        var first = new SentimentAnalysisResult(IsToxic: false, Score: 0.1f);
        var second = new SentimentAnalysisResult(IsToxic: false, Score: 0.1f);

        Assert.Equal(first, second);
    }
}
