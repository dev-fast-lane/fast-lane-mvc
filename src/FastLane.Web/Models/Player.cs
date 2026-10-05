namespace FastLane.Web.Models;

public class Player
{
    public int Id { get; set; }

    // The Identity user (AspNetUsers.Id) that owns this player
    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public int Money { get; set; }
    public int Points { get; set; }
    public int Streak { get; set; }
    public int Week { get; set; }
    public int HoursLeft { get; set; }

    public int? JobId { get; set; }
    public Job? Job { get; set; }

    public List<CareerProgress> CareerProgress { get; set; } = [];
    public List<Submission> Submissions { get; set; } = [];
    public List<Enrollment> Enrollments { get; set; } = [];
    public List<Certificate> Certificates { get; set; } = [];
}
