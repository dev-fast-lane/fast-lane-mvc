namespace FastLane.Web.Models;

// A player's XP and rank in one career. Key is PlayerId + Career (set in ApplicationDbContext).
// Not used by the game yet.
public class CareerProgress
{
    public int PlayerId { get; set; }
    public Career Career { get; set; }
    public int Xp { get; set; }
    public Rank Rank { get; set; }

    public Player? Player { get; set; }
}
