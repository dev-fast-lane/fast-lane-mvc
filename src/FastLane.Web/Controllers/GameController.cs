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
