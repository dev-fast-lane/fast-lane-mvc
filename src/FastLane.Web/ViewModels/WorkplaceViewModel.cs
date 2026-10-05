namespace FastLane.Web.ViewModels;

// A work_* building. The player can only work shifts where their own job is.
public class WorkplaceViewModel
{
    public string BuildingId { get; init; } = string.Empty;

    // Job offered here (null if none)
    public string? JobTitle { get; init; }
    public int Wage { get; init; }

    public bool WorksHere { get; init; }
    public int HoursLeft { get; init; }
}
