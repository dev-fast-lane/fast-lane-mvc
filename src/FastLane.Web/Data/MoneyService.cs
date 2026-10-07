using FastLane.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Data;

// All changes to Player.Money go through here, so the rules live in one place:
// money never goes below 0, every change is logged, and school rewards are paid once per cycle.
//
// A school's cycle: "Hjelp elev" pays once, and the exam pays only after that. Taking the exam
// (pass or fail) ends the cycle, so the next payout needs the help step again.
public class MoneyService(ApplicationDbContext db)
{
    public const int HelpReward = 30;
    public const int ExamReward = 100;

    // True if the help step has been paid in this school's current cycle
    public async Task<bool> IsHelpPaidAsync(int playerId, string buildingId)
    {
        var mine = db.MoneyTransactions.Where(t => t.PlayerId == playerId);
        var lastExam = await mine.Where(t => t.Reason == "exam:" + buildingId)
            .MaxAsync(t => (int?)t.Id) ?? 0;
        return await mine.AnyAsync(t => t.Reason == "help:" + buildingId && t.Id > lastExam);
    }

    // Pays the help reward. Returns the amount paid, or 0 if it was already paid this cycle.
    public async Task<int> PayHelpAsync(Player player, string buildingId)
    {
        if (await IsHelpPaidAsync(player.Id, buildingId))
        {
            return 0;
        }

        return await ApplyAsync(player, HelpReward, "help:" + buildingId) ? HelpReward : 0;
    }

    // Logs the exam attempt and pays the exam reward if it was passed after the help step.
    // Returns the amount paid.
    public async Task<int> PayExamAsync(Player player, string buildingId, bool passed)
    {
        var paid = passed && await IsHelpPaidAsync(player.Id, buildingId) ? ExamReward : 0;
        await ApplyAsync(player, paid, "exam:" + buildingId);
        return paid;
    }

    // Changes the money and logs it. Returns false (and changes nothing) if it would go below 0.
    public async Task<bool> ApplyAsync(Player player, int amount, string reason)
    {
        if (player.Money + amount < 0)
        {
            return false;
        }

        player.Money += amount;
        db.MoneyTransactions.Add(new MoneyTransaction { PlayerId = player.Id, Amount = amount, Reason = reason });
        await db.SaveChangesAsync();
        return true;
    }
}
