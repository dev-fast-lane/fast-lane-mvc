using FastLane.Web.Models;
using FastLane.Web.Services;
using FastLane.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FastLane.Web.Controllers;

// Enrolling, practice sessions and exams. The school page itself is GameController.Building.
[Authorize]
public class SchoolController(
    IPlayerService players,
    ISchoolService school) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int courseId)
    {
        var course = await school.GetCourseAsync(courseId);
        if (course == null)
        {
            return NotFound();
        }

        var player = await players.GetOrCreateAsync(User);
        var result = await school.EnrollAsync(player, course);
        if (result.Succeeded)
        {
            TempData["Message"] = $"Welcome to {course.Title}! Practise to unlock the exam.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }
        return BackToSchool(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Practice(int courseId)
    {
        var course = await school.GetCourseAsync(courseId);
        if (course == null)
        {
            return NotFound();
        }

        var player = await players.GetOrCreateAsync(User);
        return StartedOrBack(await school.StartPracticeAsync(player, course), course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Exam(int courseId)
    {
        var course = await school.GetCourseAsync(courseId);
        if (course == null)
        {
            return NotFound();
        }

        var player = await players.GetOrCreateAsync(User);
        return StartedOrBack(await school.StartExamAsync(player, course), course);
    }

    // Shows the current question, or the result when the attempt is finished
    public async Task<IActionResult> Attempt(int id)
    {
        var player = await players.GetOrCreateAsync(User);
        var attempt = await school.GetAttemptAsync(player, id);
        if (attempt == null)
        {
            return NotFound();
        }

        SetBuilding(attempt.SchoolId);
        return View(attempt.IsFinished ? "Result" : "Question", attempt);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Answer(AnswerInputModel input)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Choose one of the answers.";
            return RedirectToAction(nameof(Attempt), new { id = input.AttemptId });
        }

        var player = await players.GetOrCreateAsync(User);
        var result = await school.AnswerAsync(player, input);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
        }

        // Practice shows feedback right away; exams go straight to the next question
        if (result.Value is { } feedback)
        {
            SetBuilding(feedback.SchoolId);
            return View("Feedback", feedback);
        }
        return RedirectToAction(nameof(Attempt), new { id = input.AttemptId });
    }

    private IActionResult StartedOrBack(GameResult<int> result, Course course)
    {
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(Attempt), new { id = result.Value });
        }

        TempData["Error"] = result.Error;
        return BackToSchool(course);
    }

    private IActionResult BackToSchool(Course course) =>
        RedirectToAction("Building", "Game", new { id = Buildings.Schools[course.Career] });

    // Keeps the school interior around the question panel
    private void SetBuilding(string schoolId)
    {
        ViewBag.BuildingId = schoolId;
        ViewBag.BuildingName = Buildings.Names[schoolId];
        ViewData["Title"] = Buildings.Names[schoolId];
    }
}
