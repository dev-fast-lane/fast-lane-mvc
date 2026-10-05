namespace FastLane.Web.ViewModels;

public class QuestionViewModel
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? CodeSnippet { get; set; }
    public List<string> Options { get; set; } = [];
}