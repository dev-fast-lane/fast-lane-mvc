using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FastLane.Web.Data;
using FastLane.Web.Models;
using FastLane.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Controllers;

// Front page and the shared error page.
public class HomeController(ILogger<HomeController> logger, ApplicationDbContext db) : Controller
{
    // The town without a building selected; the panel shows the character
    public async Task<IActionResult> Index()
    {
        var player = await DefaultPlayer.GetAsync(db);
        var ranks = await db.CareerProgress.Where(cp => cp.PlayerId == player.Id)
            .ToDictionaryAsync(cp => cp.Career, cp => cp.Rank);
        Rank RankIn(Career c) => ranks.TryGetValue(c, out var r) ? r : Rank.Junior;

        // Full-stack Academy unlocks at Mid in every school
        var fullstackOpen = Enum.GetValues<Career>().All(c => RankIn(c) >= Rank.Mid);
        ViewBag.Character = new CharacterViewModel
        {
            PlayerName = player.Name,
            Schools =
            [
                new("Frontend School", "school_frontend", "#ef7d57", RankIn(Career.Frontend).ToString().ToUpper()),
                new("Backend School", "school_backend", "#41a6f6", RankIn(Career.Backend).ToString().ToUpper()),
                new("Database School", "school_database", "#38b764", RankIn(Career.Database).ToString().ToUpper()),
                new("Full-stack Academy", "school_fullstack", "#566c86", fullstackOpen ? "JUNIOR" : "LÅST"),
            ]
        };
        return View();
    }

    // Shared error page. id is the HTTP status code when re-executed by
    // UseStatusCodePagesWithReExecute, and null for unhandled exceptions.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? id)
    {
        if (id.HasValue)
        {
            var originalPath = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
            logger.LogWarning("Status code {StatusCode} for {Path}", id, originalPath);
        }

        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = id
        });
    }
}
