using FastLane.Web.Models;

namespace FastLane.Web.Data.Seed;

// Shape of one file in Data/Seed/Questions/*.json: all questions for one Career + Rank.
// Defaults keep missing fields from becoming null.
public class QuestionFile
{
    public Career Career { get; init; }
    public Rank Rank { get; init; }
    public List<QuestionFileItem> Questions { get; init; } = [];
}

public class QuestionFileItem
{
    public string Text { get; init; } = string.Empty;
    public string? CodeSnippet { get; init; }
    public List<string> Options { get; init; } = [];
    public int CorrectIndex { get; init; }
    public string Explanation { get; init; } = string.Empty;
}
