using FastLane.Web.Models;
using FastLane.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FastLane.Web.Controllers;

// The buildings in town, plus the job and week actions done inside them.
[Authorize]
public class GameController(
    IPlayerService players,
    IGameService game,
    ISchoolService school) : Controller
{
    public async Task<IActionResult> Building(string id)
    {
        if (id == null || !Buildings.Names.TryGetValue(id, out var name))
        {
            return NotFound();
        }

        ViewBag.BuildingId = id;
        ViewBag.BuildingName = name;
        ViewData["Title"] = name;

        var player = await players.GetOrCreateAsync(User);

        if (Buildings.CareerForSchool(id) is { } career)
        {
            return View("School", await school.GetSchoolAsync(player, career));
        }
        if (id == Buildings.JobCentre)
        {
            return View("JobCentre", await game.GetJobCentreAsync(player));
        }
        if (Buildings.IsWorkplace(id))
        {
            return View("Workplace", await game.GetWorkplaceAsync(player, id));
        }
        if (id == Buildings.Home)
        {
            return View("Home", player.Week);
        }

        // Shops, other housing and the Full-stack Academy are not part of the MVP
        return View("ComingSoon");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EndWeek()
    {
        var player = await players.GetOrCreateAsync(User);
        await game.EndWeekAsync(player);
        TempData["Message"] = $"You slept well. Week {player.Week} begins with {player.HoursLeft} hours.";
        return RedirectToAction(nameof(Building), new { id = Buildings.Home });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyForJob(int jobId)
    {
        var player = await players.GetOrCreateAsync(User);
        var result = await game.ApplyForJobAsync(player, jobId);
        ShowResult(result.Error, $"You got the job! You now work as {player.Job?.Title}.");
        return RedirectToAction(nameof(Building), new { id = Buildings.JobCentre });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Work(string buildingId)
    {
        if (buildingId == null || !Buildings.IsWorkplace(buildingId))
        {
            return NotFound();
        }

        var player = await players.GetOrCreateAsync(User);
        var result = await game.WorkShiftAsync(player, buildingId);
        ShowResult(result.Error, $"You worked {GameRules.ShiftHours} hours and earned ${result.Value}.");
        return RedirectToAction(nameof(Building), new { id = buildingId });
    }

    private void ShowResult(string? error, string success)
    {
        if (error != null)
        {
            TempData["Error"] = error;
        }
        else
        {
            TempData["Message"] = success;
        }
    }
}
