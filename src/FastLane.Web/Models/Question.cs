namespace FastLane.Web.Models;

public class Question
{
    public int Id { get; set; }
    public Career Career { get; set; }
    public Rank Level { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? CodeSnippet { get; set; }
    public List<string> Options { get; set; } = [];
    public int CorrectIndex { get; set; }
    public string Explanation { get; set; } = string.Empty;

    // Exam questions are only used in exams, the rest only in practice sessions
    public bool IsExamQuestion { get; set; }
}
