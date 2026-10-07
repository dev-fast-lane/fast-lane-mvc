using FastLane.Web.Data;
using FastLane.Web.Models;
using FastLane.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Controllers;

// Game flow in town: entering a building, answering a school question and showing the result.
public class GameController : Controller
{
    private const int PointsPerCorrectAnswer = 10;

    private readonly ApplicationDbContext _db;
    private readonly MoneyService _money;

    // The database context is injected by ASP.NET (registered in Program.cs)
    public GameController(ApplicationDbContext db, MoneyService money)
    {
        _db = db;
        _money = money;
    }

    // GET /Game/Building/{id}: shows the building in the middle panel.
    // Returns 404 if the id is not one of the buildings in Models/Buildings.cs.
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
            ViewBag.School = SchoolContent.For(career);
            var player = await DefaultPlayer.GetAsync(_db);
            ViewBag.HelpPaid = await _money.IsHelpPaidAsync(player.Id, id);
            var question = await _db.Questions
                .Where(q => q.Rank == Rank.Junior && (career == null || q.Career == career))
                .OrderBy(q => EF.Functions.Random())
                .FirstOrDefaultAsync();

            // Only safe fields go to the view, so the correct answer never reaches the HTML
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

    // POST /Game/Answer: checks the chosen option, saves it as a Submission and gives points.
    // Everything is validated here, since a POST can be sent by hand.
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

        var player = await DefaultPlayer.GetAsync(_db);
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

        // Passing the exam pays gold once the help step is done; the result page counts up from the old amount
        var money = await _money.PayExamAsync(player, input.BuildingId, isCorrect);
        TempData["MoneyDelta"] = money;
        TempData["GoldBlocked"] = isCorrect && money == 0;

        // Post/Redirect/Get: a refresh shows the result again instead of answering twice
        return RedirectToAction(nameof(Result), new { id = submission.Id, buildingId = input.BuildingId });
    }

    // POST /Game/Reward: pays the gold for helping a student in a school (step 1). Called by school.js.
    // The fix is checked in the browser, but the server pays only once per school cycle.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reward(string buildingId)
    {
        if (Buildings.Find(buildingId) == null || !buildingId.StartsWith("school_"))
        {
            return BadRequest();
        }

        // Paid once per cycle; delta is 0 if it was already paid
        var player = await DefaultPlayer.GetAsync(_db);
        var delta = await _money.PayHelpAsync(player, buildingId);
        return Json(new { money = player.Money, delta });
    }

    // GET /Game/Result/{id}?buildingId=...: shows the outcome of one submission
    // with the correct answer and the explanation.
    public async Task<IActionResult> Result(int id, string buildingId)
    {
        var building = Buildings.Find(buildingId);

        // Include loads the question in the same query, otherwise submission.Question is null
        var submission = await _db.Submissions
            .Include(s => s.Question)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (building == null || submission?.Question == null)
        {
            return NotFound();
        }

        var question = submission.Question;
        var delta = TempData["MoneyDelta"] as int? ?? 0;
        var player = await DefaultPlayer.GetAsync(_db);
        ViewBag.MoneyFrom = player.Money - delta;
        ViewBag.BuildingId = building.Id;
        ViewBag.BuildingName = building.Name;
        ViewBag.Result = new AnswerResultViewModel
        {
            QuestionText = question.Text,
            ChosenOption = question.Options[submission.ChosenIndex],
            CorrectOption = question.Options[question.CorrectIndex],
            IsCorrect = submission.IsCorrect,
            Explanation = question.Explanation,
            PointsEarned = submission.PointsEarned,
            MoneyEarned = delta,
            GoldBlocked = TempData["GoldBlocked"] as bool? ?? false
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
}
