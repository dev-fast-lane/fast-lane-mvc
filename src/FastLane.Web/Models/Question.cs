namespace FastLane.Web.Models;

// A multiple choice question. It belongs to a course through Career + Rank (no course table).
public class Question
{
    public int Id { get; set; }
    public Career Career { get; set; }
    public Rank Rank { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? CodeSnippet { get; set; }
    // Stored as a JSON array in one column
    public List<string> Options { get; set; } = [];
    // 0-based index into Options
    public int CorrectIndex { get; set; }
    public string Explanation { get; set; } = string.Empty;
}
