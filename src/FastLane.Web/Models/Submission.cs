namespace FastLane.Web.Models;

// One answer given by a player, saved by GameController.Answer.
public class Submission
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int QuestionId { get; set; }
    public int ChosenIndex { get; set; }
    public bool IsCorrect { get; set; }
    public int PointsEarned { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public Player? Player { get; set; }
    public Question? Question { get; set; }
}
