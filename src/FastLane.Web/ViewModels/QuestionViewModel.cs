namespace FastLane.Web.ViewModels;

// A question as shown to the player in a school. CorrectIndex and Explanation are left out
// on purpose, so the answer never reaches the HTML.
public class QuestionViewModel
{
    // Posted back with the answer, so the server can look up the correct option
    public int Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public string? CodeSnippet { get; set; }

    public List<string> Options { get; set; } = [];
}
