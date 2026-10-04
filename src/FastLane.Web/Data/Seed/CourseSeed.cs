using FastLane.Web.Models;

namespace FastLane.Web.Data.Seed;

// Shape of one course file in Data/Seed/Courses/*.json.
// Defaults keep missing fields from becoming null.
public class CourseSeed
{
    public string Track { get; init; } = string.Empty;
    public CourseLevel Level { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int Fee { get; init; }
    public List<QuestionSeed> Questions { get; init; } = [];
}

public class QuestionSeed
{
    public string Text { get; init; } = string.Empty;
    public string? CodeSnippet { get; init; }
    public string Explanation { get; init; } = string.Empty;
    public bool IsExamQuestion { get; init; }
    public List<AnswerOptionSeed> Options { get; init; } = [];
}

public class AnswerOptionSeed
{
    public string Text { get; init; } = string.Empty;
    public bool IsCorrect { get; init; }
}
