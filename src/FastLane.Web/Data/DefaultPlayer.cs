using FastLane.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Data;

// MVP: everyone shares one default player, since Player is not linked to a user yet.
public static class DefaultPlayer
{
    public const int StartingMoney = 100;

    // Gets the player, and creates it the first time it is needed
    public static async Task<Player> GetAsync(ApplicationDbContext db)
    {
        var player = await db.Players.FirstOrDefaultAsync();
        if (player == null)
        {
            player = new Player { Name = "Player 1", Money = StartingMoney };
            db.Players.Add(player);
            await db.SaveChangesAsync();
        }

        return player;
    }
}
