namespace FastLane.Web.Models;

// A building on the town map. Left, Top and Width are % of the 480x270 map.
public record TownBuilding(string Id, string Name, double Left, double Top, double Width);

// The single list of buildings in town. The id is also the key in road.js (ROAD.stops)
// and in the image names images/Buildings/{id}.png and images/Interiors/interior_{id}.png.
public static class Buildings
{
    // Drawn in this order, so later buildings are on top of earlier ones
    public static readonly IReadOnlyList<TownBuilding> All =
    [
        // Schools
        new("school_frontend", "Frontend School", 60.104, -5.556, 15),
        new("school_backend", "Backend School", 5.625, 28.889, 15),
        new("school_database", "Database School", 24.375, -3.704, 15),
        new("school_fullstack", "Full-stack Academy", 78.333, -8.148, 20),

        // Work
        new("work_it_help", "IT Help", 12.917, 1.852, 10),
        new("work_startup", "Startup", 42.292, -1.852, 13.333),
        new("work_office_basic", "Office", 0.208, 51.111, 11.667),
        new("work_tech_corp", "Tech Corp", 77.708, 31.111, 11.667),
        new("work_job_centre", "Job Centre", 26.25, 75.556, 13.333),

        // Shops
        new("shop_clothes", "Clothes Shop", 5.625, 73.704, 13.333),

        // Housing
        new("housing_apartment_block", "Apartments", 0.625, 2.222, 11.667),
        new("housing_penthouse", "Penthouse", 88.542, 19.259, 10),
        new("housing_student_dorm", "Student Dorm", 84.792, 69.259, 11.667),
        new("housing_small_house", "Small House", 57.708, 79.259, 10),
        new("housing_tent", "Tent", 73.75, 84.667, 8.333),
    ];

    public static TownBuilding? Find(string? id) => All.FirstOrDefault(b => b.Id == id);
}
