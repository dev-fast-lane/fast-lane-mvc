namespace FastLane.Web.Models;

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
