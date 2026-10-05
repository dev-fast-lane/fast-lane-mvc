using System.Security.Claims;
using FastLane.Web.Data;
using FastLane.Web.Models;
using FastLane.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Services;

public interface IPlayerService
{
    // The player of the logged-in user. Created with start values on the first visit.
    Task<Player> GetOrCreateAsync(ClaimsPrincipal user);

    // Status bar data, or null when nobody is logged in or the player is not created yet
    Task<PlayerStatusViewModel?> GetStatusAsync(ClaimsPrincipal user);
}

public class PlayerService(
    ApplicationDbContext db,
    UserManager<IdentityUser> userManager,
    ILogger<PlayerService> logger) : IPlayerService
{
    public async Task<Player> GetOrCreateAsync(ClaimsPrincipal user)
    {
        var userId = userManager.GetUserId(user)
            ?? throw new InvalidOperationException("GetOrCreateAsync needs a logged-in user.");

        var player = await db.Players
            .Include(p => p.Job)
            .FirstOrDefaultAsync(p => p.UserId == userId);
        if (player != null)
        {
            return player;
        }

        player = new Player
        {
            UserId = userId,
            Name = user.Identity?.Name ?? "Player",
            Money = GameRules.StartMoney,
            Week = 1,
            HoursLeft = GameRules.HoursPerWeek
        };
        db.Players.Add(player);
        await db.SaveChangesAsync();

        // Every user who plays gets the Player role
        var identityUser = await userManager.FindByIdAsync(userId);
        if (identityUser != null && !await userManager.IsInRoleAsync(identityUser, Roles.Player))
        {
            await userManager.AddToRoleAsync(identityUser, Roles.Player);
        }

        logger.LogInformation("Created player {PlayerId} for user {UserId}", player.Id, userId);
        return player;
    }

    public async Task<PlayerStatusViewModel?> GetStatusAsync(ClaimsPrincipal user)
    {
        var userId = userManager.GetUserId(user);
        if (userId == null)
        {
            return null;
        }

        return await db.Players
            .Where(p => p.UserId == userId)
            .Select(p => new PlayerStatusViewModel
            {
                Name = p.Name,
                Money = p.Money,
                Week = p.Week,
                HoursLeft = p.HoursLeft,
                HoursPerWeek = GameRules.HoursPerWeek,
                JobTitle = p.Job != null ? p.Job.Title : null
            })
            .FirstOrDefaultAsync();
    }
}
