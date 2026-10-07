using FastLane.Web.Data;
using Microsoft.AspNetCore.Mvc;

namespace FastLane.Web.ViewComponents;

// The shared money counter (design: MoneyTracker). Reads Player.Money, so it looks the same everywhere.
// From is the amount to count up/down from; leave it null to show the current amount without animation.
public class MoneyTrackerViewComponent(ApplicationDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int? from = null)
    {
        var player = await DefaultPlayer.GetAsync(db);
        return View(new MoneyTrackerModel(player.Money, from ?? player.Money));
    }
}

public record MoneyTrackerModel(int Money, int From);
