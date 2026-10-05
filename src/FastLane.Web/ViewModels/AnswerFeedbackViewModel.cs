namespace FastLane.Web.ViewModels;

// Instant feedback after a practice answer.
public class AnswerFeedbackViewModel
{
    public int AttemptId { get; init; }
    public string CourseTitle { get; init; } = string.Empty;
    public string SchoolId { get; init; } = string.Empty;
    public bool IsCorrect { get; init; }
    public string QuestionText { get; init; } = string.Empty;
    public string ChosenAnswer { get; init; } = string.Empty;
    public string CorrectAnswer { get; init; } = string.Empty;
    public string Explanation { get; init; } = string.Empty;
    public int QuestionNumber { get; init; }
    public int QuestionCount { get; init; }
}
