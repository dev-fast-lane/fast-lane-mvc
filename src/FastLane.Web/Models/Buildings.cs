namespace FastLane.Web.Models;

// The buildings in town. The id is the shared key with _Town.cshtml, road.js
// and the image names (see CLAUDE.md).
public static class Buildings
{
    public const string JobCentre = "work_job_centre";
    public const string Home = "housing_tent";

    public static readonly IReadOnlyDictionary<string, string> Names = new Dictionary<string, string>
    {
        ["school_frontend"] = "Frontend School",
        ["school_backend"] = "Backend School",
        ["school_database"] = "Database School",
        ["school_fullstack"] = "Full-stack Academy",
        ["work_it_help"] = "IT Help",
        ["work_startup"] = "Startup",
        ["work_office_basic"] = "Office",
        ["work_tech_corp"] = "Tech Corp",
        [JobCentre] = "Job Centre",
        ["shop_clothes"] = "Clothes Shop",
        ["housing_apartment_block"] = "Apartments",
        ["housing_penthouse"] = "Penthouse",
        ["housing_student_dorm"] = "Student Dorm",
        ["housing_small_house"] = "Small House",
        [Home] = "Tent",
    };

    // The school that teaches each career
    public static readonly IReadOnlyDictionary<Career, string> Schools = new Dictionary<Career, string>
    {
        [Career.Frontend] = "school_frontend",
        [Career.Backend] = "school_backend",
        [Career.Database] = "school_database",
    };

    public static bool IsWorkplace(string id) =>
        Names.ContainsKey(id) && id.StartsWith("work_") && id != JobCentre;

    public static Career? CareerForSchool(string id)
    {
        foreach (var (career, schoolId) in Schools)
        {
            if (schoolId == id)
            {
                return career;
            }
        }
        return null;
    }
}
