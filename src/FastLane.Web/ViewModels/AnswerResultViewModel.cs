namespace FastLane.Web.ViewModels;

// The result shown after the player has answered. Unlike QuestionViewModel this
// includes the correct answer and the explanation, since the answer is already given.
public class AnswerResultViewModel
{
    public string QuestionText { get; set; } = string.Empty;
    public string ChosenOption { get; set; } = string.Empty;
    public string CorrectOption { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public int PointsEarned { get; set; }
}