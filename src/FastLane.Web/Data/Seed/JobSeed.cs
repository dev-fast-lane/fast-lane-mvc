using FastLane.Web.Models;

namespace FastLane.Web.Data.Seed;

// The career ladder from IT support to Tech Lead, one job per workplace.
public static class JobSeed
{
    public static Job[] Jobs =>
    [
        new() { Title = "IT Support", BuildingId = "work_it_help", Wage = 40,
                RequiredLevel = Rank.Junior, RequiredCertificates = 1 },
        new() { Title = "Junior Developer", BuildingId = "work_office_basic", Wage = 70,
                RequiredLevel = Rank.Mid, RequiredCertificates = 1 },
        new() { Title = "Startup Developer", BuildingId = "work_startup", Wage = 100,
                RequiredLevel = Rank.Senior, RequiredCertificates = 1 },
        new() { Title = "Tech Lead", BuildingId = "work_tech_corp", Wage = 150,
                RequiredLevel = Rank.Senior, RequiredCertificates = 3 },
    ];
}
