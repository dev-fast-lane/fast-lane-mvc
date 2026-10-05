using FastLane.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FastLane.Web.Controllers;

public class GameController : Controller
{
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
