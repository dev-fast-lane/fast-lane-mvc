namespace FastLane.Web.Models;

// A job is worked at one of the work_* buildings in town.
// To get it the player needs RequiredCertificates certificates at RequiredLevel
// or higher, in any career.
public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BuildingId { get; set; } = string.Empty;
    public int Wage { get; set; }
    public Rank RequiredLevel { get; set; }
    public int RequiredCertificates { get; set; }
}
