namespace FastLane.Web.Models;

// One course per career and level (unique Career + Level).
// Its questions are the Question rows with the same Career and Level.
public class Course
{
    public int Id { get; set; }
    public Career Career { get; set; }
    public Rank Level { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Fee { get; set; }
}
