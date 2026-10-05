namespace FastLane.Web.Models;

// One practice session or exam. The questions are drawn when it starts,
// so the server always knows which question the player should answer next.
public class Attempt
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int CourseId { get; set; }
    public bool IsExam { get; set; }
    public int Week { get; set; }

    public List<int> QuestionIds { get; set; } = [];
    public int CurrentIndex { get; set; }
    public int Score { get; set; }
    public bool IsFinished { get; set; }
    public bool Passed { get; set; }

    public Player? Player { get; set; }
    public Course? Course { get; set; }
}
