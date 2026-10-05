namespace FastLane.Web.ViewModels;

// Shown in the status bar above the town and by the clock.
public class PlayerStatusViewModel
{
    public string Name { get; init; } = string.Empty;
    public int Money { get; init; }
    public int Week { get; init; }
    public int HoursLeft { get; init; }
    public int HoursPerWeek { get; init; }
    public string? JobTitle { get; init; }

    // Frame 0-24 of images/Clock, showing how much of the week is used
    public int ClockFrame => HoursPerWeek == 0 ? 0 : (HoursPerWeek - HoursLeft) * 24 / HoursPerWeek;
}
