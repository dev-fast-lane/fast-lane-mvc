namespace FastLane.Web.Models;

public class CareerProgress
{
    public int PlayerId { get; set; }
    public Career Career { get; set; }
    public int Xp { get; set; }
    public Rank Rank { get; set; }

    public Player? Player { get; set; }
}
