namespace FastLane.Web.Models;

// The player's game state. MVP: not linked to a user yet, GameController uses one
// shared default player. Money and Streak are not used yet.
public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Money { get; set; }
    public int Points { get; set; }
    public int Streak { get; set; }

    public List<CareerProgress> CareerProgress { get; set; } = [];
    public List<Submission> Submissions { get; set; } = [];
}
