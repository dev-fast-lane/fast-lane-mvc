using FastLane.Web.Models;

namespace FastLane.Web.ViewModels;

public class JobCentreViewModel
{
    public string? CurrentJobTitle { get; init; }
    public List<JobOfferViewModel> Jobs { get; init; } = [];
}

public class JobOfferViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Workplace { get; init; } = string.Empty;
    public int Wage { get; init; }
    public Rank RequiredLevel { get; init; }
    public int RequiredCertificates { get; init; }
    public bool IsEligible { get; init; }
    public bool IsCurrentJob { get; init; }
}
