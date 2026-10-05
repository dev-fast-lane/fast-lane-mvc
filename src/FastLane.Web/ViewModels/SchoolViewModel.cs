using FastLane.Web.Models;

namespace FastLane.Web.ViewModels;

public enum CourseState
{
    Locked,
    NotEnrolled,
    Practising,
    ExamUnlocked,
    Certified
}

// The school page for one career, with its Junior, Mid and Senior course.
public class SchoolViewModel
{
    public Career Career { get; init; }
    public int Money { get; init; }
    public int HoursLeft { get; init; }
    public List<CourseCardViewModel> Courses { get; init; } = [];
}

public class CourseCardViewModel
{
    public int CourseId { get; init; }
    public Rank Level { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int Fee { get; init; }
    public CourseState State { get; init; }
    public int CorrectPracticeAnswers { get; init; }

    // True after the first exam attempt, then the exam costs ExamFee
    public bool IsRetake { get; init; }
    public int ExamFee { get; init; }
}
