using FastLane.Web.ViewModels;
using Microsoft.EntityFrameworkCore;
using FastLane.Web.Data;
using FastLane.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FastLane.Web.Controllers;

public class GameController : Controller
{

    private readonly ApplicationDbContext _db;

    public GameController(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task<IActionResult> Building(string id)
    {
        var building = Buildings.Find(id);
        if (building == null)
        {
            return NotFound();
        }

        ViewBag.BuildingId = building.Id;
        ViewBag.BuildingName = building.Name;

        if (id.StartsWith("school_"))
        {
            var career = CareerForBuilding(id);
            var question = await _db.Questions
                .Where(q => q.Rank == Rank.Junior && (career == null || q.Career == career))
                .OrderBy(q => EF.Functions.Random())
                .FirstOrDefaultAsync();

            if (question != null)
            {
                ViewBag.Question = new QuestionViewModel
                {
                    Id = question.Id,
                    Text = question.Text,
                    CodeSnippet = question.CodeSnippet,
                    Options = question.Options
                };
            }
        }
        return View();
    }

    // Maps a school building to its career. Returns null for buildings that are not a school
    // with its own career (school_fullstack uses questions from every career).
    private static Career? CareerForBuilding(string buildingId) => buildingId switch
    {
        "school_frontend" => Career.Frontend,
        "school_backend" => Career.Backend,
        "school_database" => Career.Database,
        _ => null
    };
}
