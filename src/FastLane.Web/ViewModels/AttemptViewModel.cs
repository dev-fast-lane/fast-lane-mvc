using FastLane.Web.Models;

namespace FastLane.Web.ViewModels;

// A practice session or exam: either the next question or, when finished, the result.
public class AttemptViewModel
{
    public int AttemptId { get; init; }
    public string CourseTitle { get; init; } = string.Empty;
    public Rank Level { get; init; }
    public bool IsExam { get; init; }
    public string SchoolId { get; init; } = string.Empty;

    public int QuestionNumber { get; init; }
    public int QuestionCount { get; init; }
    public int Score { get; init; }

    public bool IsFinished { get; init; }
    public bool Passed { get; init; }

    // Progress towards the exam, shown after a practice session
    public int CorrectPracticeAnswers { get; init; }

    // Null when the attempt is finished
    public QuestionViewModel? Question { get; init; }
}

public class QuestionViewModel
{
    public int Id { get; init; }
    public string Text { get; init; } = string.Empty;
    public string? CodeSnippet { get; init; }

    // Shuffled for display. Index is the position in Question.Options, which is what gets posted.
    public List<(int Index, string Text)> Options { get; init; } = [];
}
