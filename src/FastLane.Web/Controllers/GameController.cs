using FastLane.Web.Data;
using Microsoft.AspNetCore.Mvc;

namespace FastLane.Web.Controllers;

public class GameController : Controller
{

    private readonly ApplicationDbContext _db;

    public GameController(ApplicationDbContext db)
    {
        _db = db;
    }
    private static readonly Dictionary<string, string> Buildings = new()
    {
        ["school_frontend"] = "Frontend School",
        ["school_backend"] = "Backend School",
        ["school_database"] = "Database School",
        ["school_fullstack"] = "Full-stack Academy",
        ["work_it_help"] = "IT Help",
        ["work_startup"] = "Startup",
        ["work_office_basic"] = "Office",
        ["work_tech_corp"] = "Tech Corp",
        ["work_job_centre"] = "Job Centre",
        ["shop_clothes"] = "Clothes Shop",
        ["housing_apartment_block"] = "Apartments",
        ["housing_penthouse"] = "Penthouse",
        ["housing_student_dorm"] = "Student Dorm",
        ["housing_small_house"] = "Small House",
        ["housing_tent"] = "Tent",
    };
    public IActionResult Building(string id)
    {
        var building = Buildings.Find(id);
        if (building == null)
        {
            return NotFound();
        }

        ViewBag.BuildingId = building.Id;
        ViewBag.BuildingName = building.Name;
        return View();
    }


}
