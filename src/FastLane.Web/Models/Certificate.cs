namespace FastLane.Web.Models;

// Proof that a player passed the exam of a course (unique PlayerId + CourseId).
public class Certificate
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int CourseId { get; set; }
    public int Week { get; set; }

    public Player? Player { get; set; }
    public Course? Course { get; set; }
}
