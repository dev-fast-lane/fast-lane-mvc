using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FastLane.Web.Models;

namespace FastLane.Web.Controllers;

// Front page and the shared error page.
public class HomeController(ILogger<HomeController> logger) : Controller
{
    // The town without a building selected; the panel shows the character
    public IActionResult Index()
    {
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
