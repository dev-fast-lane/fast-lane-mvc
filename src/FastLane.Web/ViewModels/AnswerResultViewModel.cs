namespace FastLane.Web.ViewModels;

// The result shown after the player has answered. Unlike QuestionViewModel this
// includes the correct answer and the explanation, since the answer is already given.
public class AnswerResultViewModel
{
    public string QuestionText { get; set; } = string.Empty;

    // Option texts, not indexes, so the view does not need to look them up
    public string ChosenOption { get; set; } = string.Empty;
    public string CorrectOption { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
    public string Explanation { get; set; } = string.Empty;

    public int PointsEarned { get; set; }

    public int MoneyEarned { get; set; }

    // Correct, but no gold because the help step was not done in this cycle
    public bool GoldBlocked { get; set; }
}
