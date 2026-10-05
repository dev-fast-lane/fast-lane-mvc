using FastLane.Web.Data;
using FastLane.Web.Models;
using FastLane.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Controllers;

public class GameController : Controller
{
    private const int PointsPerCorrectAnswer = 10;

    private readonly ApplicationDbContext _db;

    public GameController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Building(string id)
    {
        var building = Buildings.Find(id);
        if (building == null)
        {
            return NotFound();
        }

        ViewBag.BuildingId = building.Id;
        ViewBag.BuildingName = building.Name;

        // Schools show a random Junior question for their career; Full-stack picks from all careers
        if (id.StartsWith("school_"))
        {
            var career = CareerForBuilding(id);
            var question = await _db.Questions
                .Where(q => q.Rank == Rank.Junior && (career == null || q.Career == career))
                .OrderBy(q => EF.Functions.Random())
                .FirstOrDefaultAsync();

            if (question != null)
            {
                ViewBag.Question = new QuestionViewModel
                {
                    Id = question.Id,
                    Text = question.Text,
                    CodeSnippet = question.CodeSnippet,
                    Options = question.Options
                };
            }
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Answer(AnswerInputModel input)
    {
        if (!ModelState.IsValid || Buildings.Find(input.BuildingId) == null)
        {
            return BadRequest();
        }

        var question = await _db.Questions.FindAsync(input.QuestionId);
        if (question == null)
        {
            return NotFound();
        }

        // The index must point to one of this question's options
        var chosenIndex = input.ChosenIndex!.Value;
        if (chosenIndex >= question.Options.Count)
        {
            return BadRequest();
        }

        var isCorrect = chosenIndex == question.CorrectIndex;
        var points = isCorrect ? PointsPerCorrectAnswer : 0;

        var player = await GetDefaultPlayerAsync();
        var submission = new Submission
        {
            PlayerId = player.Id,
            QuestionId = question.Id,
            ChosenIndex = chosenIndex,
            IsCorrect = isCorrect,
            PointsEarned = points
        };
        _db.Submissions.Add(submission);
        player.Points += points;
        await _db.SaveChangesAsync();

        // Post/Redirect/Get: a refresh shows the result again instead of answering twice
        return RedirectToAction(nameof(Result), new { id = submission.Id, buildingId = input.BuildingId });
    }

    public async Task<IActionResult> Result(int id, string buildingId)
    {
        var building = Buildings.Find(buildingId);
        var submission = await _db.Submissions
            .Include(s => s.Question)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (building == null || submission?.Question == null)
        {
            return NotFound();
        }

        var question = submission.Question;
        ViewBag.BuildingId = building.Id;
        ViewBag.BuildingName = building.Name;
        ViewBag.Result = new AnswerResultViewModel
        {
            QuestionText = question.Text,
            ChosenOption = question.Options[submission.ChosenIndex],
            CorrectOption = question.Options[question.CorrectIndex],
            IsCorrect = submission.IsCorrect,
            Explanation = question.Explanation,
            PointsEarned = submission.PointsEarned
        };

        // Same page as the building, the panel shows the result instead of a question
        return View(nameof(Building));
    }

    // Maps a school building to its career. Returns null for buildings that are not a school
    // with its own career (school_fullstack uses questions from every career).
    private static Career? CareerForBuilding(string buildingId) => buildingId switch
    {
        "school_frontend" => Career.Frontend,
        "school_backend" => Career.Backend,
        "school_database" => Career.Database,
        _ => null
    };

    // MVP: everyone shares one default player, since Player is not linked to a user yet.
    // Creates the player the first time it is needed.
    private async Task<Player> GetDefaultPlayerAsync()
    {
        var player = await _db.Players.FirstOrDefaultAsync();
        if (player == null)
        {
            player = new Player { Name = "Player 1" };
            _db.Players.Add(player);
            await _db.SaveChangesAsync();
        }

        return player;
    }
}