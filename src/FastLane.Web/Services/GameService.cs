using FastLane.Web.Data;
using FastLane.Web.Models;
using FastLane.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Services;

// Hours, money, weeks and jobs. Every check on hours and money goes through TrySpend.
public interface IGameService
{
    // Checks that the player has enough hours and money and takes them.
    // Does not save; the caller saves together with the rest of the action.
    GameResult TrySpend(Player player, int hours, int money, string action);

    Task EndWeekAsync(Player player);

    Task<JobCentreViewModel> GetJobCentreAsync(Player player);
    Task<GameResult> ApplyForJobAsync(Player player, int jobId);

    Task<WorkplaceViewModel> GetWorkplaceAsync(Player player, string buildingId);
    Task<GameResult<int>> WorkShiftAsync(Player player, string buildingId);
}

public class GameService(ApplicationDbContext db, ILogger<GameService> logger) : IGameService
{
    public GameResult TrySpend(Player player, int hours, int money, string action)
    {
        if (player.HoursLeft < hours)
        {
            logger.LogWarning("Player {PlayerId} tried to {Action} with {HoursLeft} of {Hours} hours left",
                player.Id, action, player.HoursLeft, hours);
            return GameResult.Fail($"You need {hours} hours to {action}, but only have {player.HoursLeft} left this week.");
        }

        if (player.Money < money)
        {
            logger.LogWarning("Player {PlayerId} tried to {Action} with {Money} of {Cost} money",
                player.Id, action, player.Money, money);
            return GameResult.Fail($"You need ${money} to {action}, but only have ${player.Money}.");
        }

        player.HoursLeft -= hours;
        player.Money -= money;
        return GameResult.Ok();
    }

    public async Task EndWeekAsync(Player player)
    {
        player.Week++;
        player.HoursLeft = GameRules.HoursPerWeek;
        await db.SaveChangesAsync();
    }

    public async Task<JobCentreViewModel> GetJobCentreAsync(Player player)
    {
        var certificateLevels = await GetCertificateLevelsAsync(player);
        var jobs = await db.Jobs.OrderBy(j => j.Wage).ToListAsync();

        return new JobCentreViewModel
        {
            CurrentJobTitle = player.Job?.Title,
            Jobs = jobs.Select(j => new JobOfferViewModel
            {
                Id = j.Id,
                Title = j.Title,
                Workplace = Buildings.Names.GetValueOrDefault(j.BuildingId, j.BuildingId),
                Wage = j.Wage,
                RequiredLevel = j.RequiredLevel,
                RequiredCertificates = j.RequiredCertificates,
                IsEligible = MeetsRequirements(j, certificateLevels),
                IsCurrentJob = j.Id == player.JobId
            }).ToList()
        };
    }

    public async Task<GameResult> ApplyForJobAsync(Player player, int jobId)
    {
        var job = await db.Jobs.FindAsync(jobId);
        if (job == null)
        {
            logger.LogWarning("Player {PlayerId} applied for missing job {JobId}", player.Id, jobId);
            return GameResult.Fail("That job does not exist.");
        }

        if (player.JobId == job.Id)
        {
            return GameResult.Fail($"You already work as {job.Title}.");
        }

        if (!MeetsRequirements(job, await GetCertificateLevelsAsync(player)))
        {
            logger.LogWarning("Player {PlayerId} applied for job {JobId} without the required certificates",
                player.Id, jobId);
            return GameResult.Fail($"{job.Title} needs {job.RequiredCertificates} certificate(s) at {job.RequiredLevel} level or higher.");
        }

        player.Job = job;
        await db.SaveChangesAsync();
        return GameResult.Ok();
    }

    public async Task<WorkplaceViewModel> GetWorkplaceAsync(Player player, string buildingId)
    {
        var job = await db.Jobs.FirstOrDefaultAsync(j => j.BuildingId == buildingId);
        return new WorkplaceViewModel
        {
            BuildingId = buildingId,
            JobTitle = job?.Title,
            Wage = job?.Wage ?? 0,
            WorksHere = job != null && player.JobId == job.Id,
            HoursLeft = player.HoursLeft
        };
    }

    // Returns the wage that was earned
    public async Task<GameResult<int>> WorkShiftAsync(Player player, string buildingId)
    {
        if (player.Job == null || player.Job.BuildingId != buildingId)
        {
            logger.LogWarning("Player {PlayerId} tried to work at {BuildingId} without a job there",
                player.Id, buildingId);
            return GameResult<int>.Fail("You do not work here. Get a job at the Job Centre first.");
        }

        var spend = TrySpend(player, GameRules.ShiftHours, 0, "work a shift");
        if (!spend.Succeeded)
        {
            return GameResult<int>.Fail(spend.Error!);
        }

        player.Money += player.Job.Wage;
        await db.SaveChangesAsync();
        return GameResult<int>.Ok(player.Job.Wage);
    }

    private async Task<List<Rank>> GetCertificateLevelsAsync(Player player) =>
        await db.Certificates
            .Where(c => c.PlayerId == player.Id)
            .Select(c => c.Course!.Level)
            .ToListAsync();

    // A certificate at a higher level also counts for a lower requirement
    private static bool MeetsRequirements(Job job, List<Rank> certificateLevels) =>
        certificateLevels.Count(level => level >= job.RequiredLevel) >= job.RequiredCertificates;
}
