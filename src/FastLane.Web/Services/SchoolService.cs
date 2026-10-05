using FastLane.Web.Data;
using FastLane.Web.Models;
using FastLane.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Services;

// Courses, practice sessions and exams.
public interface ISchoolService
{
    Task<Course?> GetCourseAsync(int courseId);
    Task<SchoolViewModel> GetSchoolAsync(Player player, Career career);

    Task<GameResult> EnrollAsync(Player player, Course course);

    // Both return the id of the new attempt
    Task<GameResult<int>> StartPracticeAsync(Player player, Course course);
    Task<GameResult<int>> StartExamAsync(Player player, Course course);

    // Null if the attempt does not exist or belongs to another player
    Task<AttemptViewModel?> GetAttemptAsync(Player player, int attemptId);

    // Feedback is returned for practice answers; exam answers get no feedback until the end
    Task<GameResult<AnswerFeedbackViewModel?>> AnswerAsync(Player player, AnswerInputModel input);
}

public class SchoolService(
    ApplicationDbContext db,
    IGameService game,
    ILogger<SchoolService> logger) : ISchoolService
{
    public Task<Course?> GetCourseAsync(int courseId) =>
        db.Courses.FirstOrDefaultAsync(c => c.Id == courseId);

    public async Task<SchoolViewModel> GetSchoolAsync(Player player, Career career)
    {
        var courses = await db.Courses
            .Where(c => c.Career == career)
            .OrderBy(c => c.Level)
            .ToListAsync();
        var courseIds = courses.Select(c => c.Id).ToList();

        var enrollments = await db.Enrollments
            .Where(e => e.PlayerId == player.Id && courseIds.Contains(e.CourseId))
            .ToDictionaryAsync(e => e.CourseId);
        var certified = await db.Certificates
            .Where(c => c.PlayerId == player.Id && courseIds.Contains(c.CourseId))
            .Select(c => c.CourseId)
            .ToListAsync();
        var examTaken = await db.Attempts
            .Where(a => a.PlayerId == player.Id && a.IsExam && courseIds.Contains(a.CourseId))
            .Select(a => a.CourseId)
            .Distinct()
            .ToListAsync();

        var cards = new List<CourseCardViewModel>();
        foreach (var course in courses)
        {
            enrollments.TryGetValue(course.Id, out var enrollment);
            var isRetake = examTaken.Contains(course.Id);

            // A level is unlocked when the course before it in this career is certified
            var previous = courses.LastOrDefault(c => c.Level < course.Level);
            var unlocked = previous == null || certified.Contains(previous.Id);

            cards.Add(new CourseCardViewModel
            {
                CourseId = course.Id,
                Level = course.Level,
                Title = course.Title,
                Description = course.Description,
                Fee = course.Fee,
                CorrectPracticeAnswers = enrollment?.CorrectPracticeAnswers ?? 0,
                IsRetake = isRetake,
                ExamFee = isRetake ? GameRules.RetakeFee(course) : 0,
                State = certified.Contains(course.Id) ? CourseState.Certified
                    : !unlocked ? CourseState.Locked
                    : enrollment == null ? CourseState.NotEnrolled
                    : enrollment.CorrectPracticeAnswers >= GameRules.PracticeAnswersForExam ? CourseState.ExamUnlocked
                    : CourseState.Practising
            });
        }

        return new SchoolViewModel
        {
            Career = career,
            Money = player.Money,
            HoursLeft = player.HoursLeft,
            Courses = cards
        };
    }

    public async Task<GameResult> EnrollAsync(Player player, Course course)
    {
        if (await FindEnrollmentAsync(player, course) != null)
        {
            return GameResult.Fail($"You are already enrolled in {course.Title}.");
        }

        if (!await IsUnlockedAsync(player, course))
        {
            logger.LogWarning("Player {PlayerId} tried to enroll in locked course {CourseId}", player.Id, course.Id);
            return GameResult.Fail($"{course.Title} is locked. Pass the level below it first.");
        }

        var spend = game.TrySpend(player, 0, course.Fee, $"enroll in {course.Title}");
        if (!spend.Succeeded)
        {
            return spend;
        }

        db.Enrollments.Add(new Enrollment { PlayerId = player.Id, CourseId = course.Id, Week = player.Week });
        await db.SaveChangesAsync();
        return GameResult.Ok();
    }

    public async Task<GameResult<int>> StartPracticeAsync(Player player, Course course)
    {
        if (await FindEnrollmentAsync(player, course) == null)
        {
            logger.LogWarning("Player {PlayerId} tried to practise course {CourseId} without enrolling", player.Id, course.Id);
            return GameResult<int>.Fail($"Enroll in {course.Title} before you practise.");
        }

        return await StartAttemptAsync(player, course, isExam: false, GameRules.PracticeHours, money: 0);
    }

    public async Task<GameResult<int>> StartExamAsync(Player player, Course course)
    {
        var enrollment = await FindEnrollmentAsync(player, course);
        if (enrollment == null || enrollment.CorrectPracticeAnswers < GameRules.PracticeAnswersForExam)
        {
            logger.LogWarning("Player {PlayerId} tried to take the locked exam of course {CourseId}", player.Id, course.Id);
            return GameResult<int>.Fail(
                $"The exam unlocks after {GameRules.PracticeAnswersForExam} correct practice answers.");
        }

        if (await db.Certificates.AnyAsync(c => c.PlayerId == player.Id && c.CourseId == course.Id))
        {
            return GameResult<int>.Fail($"You already have the {course.Title} certificate.");
        }

        // The first exam is included in the fee, a retake costs part of it again
        var isRetake = await db.Attempts.AnyAsync(a => a.PlayerId == player.Id && a.CourseId == course.Id && a.IsExam);
        var money = isRetake ? GameRules.RetakeFee(course) : 0;

        return await StartAttemptAsync(player, course, isExam: true, GameRules.ExamHours, money);
    }

    public async Task<AttemptViewModel?> GetAttemptAsync(Player player, int attemptId)
    {
        var attempt = await FindAttemptAsync(player, attemptId);
        if (attempt == null)
        {
            return null;
        }

        QuestionViewModel? question = null;
        if (!attempt.IsFinished)
        {
            var current = await db.Questions.FindAsync(attempt.QuestionIds[attempt.CurrentIndex]);
            if (current == null)
            {
                logger.LogError("Question {QuestionId} in attempt {AttemptId} no longer exists",
                    attempt.QuestionIds[attempt.CurrentIndex], attempt.Id);
                return null;
            }

            question = new QuestionViewModel
            {
                Id = current.Id,
                Text = current.Text,
                CodeSnippet = current.CodeSnippet,
                Options = current.Options
                    .Select((text, index) => (index, text))
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList()
            };
        }

        var enrollment = await FindEnrollmentAsync(player, attempt.Course!);

        return new AttemptViewModel
        {
            AttemptId = attempt.Id,
            CourseTitle = attempt.Course!.Title,
            Level = attempt.Course.Level,
            IsExam = attempt.IsExam,
            SchoolId = Buildings.Schools[attempt.Course.Career],
            QuestionNumber = attempt.CurrentIndex + 1,
            QuestionCount = attempt.QuestionIds.Count,
            Score = attempt.Score,
            IsFinished = attempt.IsFinished,
            Passed = attempt.Passed,
            CorrectPracticeAnswers = enrollment?.CorrectPracticeAnswers ?? 0,
            Question = question
        };
    }

    public async Task<GameResult<AnswerFeedbackViewModel?>> AnswerAsync(Player player, AnswerInputModel input)
    {
        var attempt = await FindAttemptAsync(player, input.AttemptId);
        if (attempt == null || attempt.IsFinished)
        {
            return GameResult<AnswerFeedbackViewModel?>.Fail("This session is already finished.");
        }

        // Stops double answers from a refresh, the back button or an old tab
        var questionId = attempt.QuestionIds[attempt.CurrentIndex];
        if (input.QuestionId != questionId)
        {
            logger.LogWarning("Player {PlayerId} answered question {Posted} but attempt {AttemptId} is on {Current}",
                player.Id, input.QuestionId, attempt.Id, questionId);
            return GameResult<AnswerFeedbackViewModel?>.Fail("That question was already answered.");
        }

        var question = await db.Questions.FindAsync(questionId);
        var chosen = input.ChosenIndex!.Value;
        if (question == null || chosen >= question.Options.Count)
        {
            logger.LogWarning("Player {PlayerId} sent an invalid answer for question {QuestionId}", player.Id, questionId);
            return GameResult<AnswerFeedbackViewModel?>.Fail("That answer is not one of the options.");
        }

        var isCorrect = chosen == question.CorrectIndex;
        RecordAnswer(player, question, chosen, isCorrect);

        if (isCorrect)
        {
            attempt.Score++;
            if (!attempt.IsExam)
            {
                var enrollment = await FindEnrollmentAsync(player, attempt.Course!);
                enrollment!.CorrectPracticeAnswers++;
            }
        }

        attempt.CurrentIndex++;
        if (attempt.CurrentIndex == attempt.QuestionIds.Count)
        {
            FinishAttempt(player, attempt);
        }

        await db.SaveChangesAsync();

        if (attempt.IsExam)
        {
            return GameResult<AnswerFeedbackViewModel?>.Ok(null);
        }

        return GameResult<AnswerFeedbackViewModel?>.Ok(new AnswerFeedbackViewModel
        {
            AttemptId = attempt.Id,
            CourseTitle = attempt.Course!.Title,
            SchoolId = Buildings.Schools[attempt.Course.Career],
            IsCorrect = isCorrect,
            QuestionText = question.Text,
            ChosenAnswer = question.Options[chosen],
            CorrectAnswer = question.Options[question.CorrectIndex],
            Explanation = question.Explanation,
            QuestionNumber = attempt.CurrentIndex,
            QuestionCount = attempt.QuestionIds.Count
        });
    }

    // Pays for the session and draws random questions for it
    private async Task<GameResult<int>> StartAttemptAsync(Player player, Course course, bool isExam, int hours, int money)
    {
        var questionIds = await db.Questions
            .Where(q => q.Career == course.Career && q.Level == course.Level && q.IsExamQuestion == isExam)
            .Select(q => q.Id)
            .ToListAsync();
        if (questionIds.Count == 0)
        {
            logger.LogError("Course {CourseId} has no {Kind} questions", course.Id, isExam ? "exam" : "practice");
            return GameResult<int>.Fail("This course has no questions yet. Try again later.");
        }

        var action = isExam ? $"take the {course.Title} exam" : $"practise {course.Title}";
        var spend = game.TrySpend(player, hours, money, action);
        if (!spend.Succeeded)
        {
            return GameResult<int>.Fail(spend.Error!);
        }

        var attempt = new Attempt
        {
            PlayerId = player.Id,
            CourseId = course.Id,
            IsExam = isExam,
            Week = player.Week,
            QuestionIds = questionIds
                .OrderBy(_ => Random.Shared.Next())
                .Take(GameRules.QuestionsPerSession)
                .ToList()
        };
        db.Attempts.Add(attempt);
        await db.SaveChangesAsync();
        return GameResult<int>.Ok(attempt.Id);
    }

    private void RecordAnswer(Player player, Question question, int chosen, bool isCorrect)
    {
        var points = isCorrect ? GameRules.PointsPerCorrectAnswer : 0;
        player.Points += points;
        player.Streak = isCorrect ? player.Streak + 1 : 0;

        db.Submissions.Add(new Submission
        {
            PlayerId = player.Id,
            QuestionId = question.Id,
            ChosenIndex = chosen,
            IsCorrect = isCorrect,
            PointsEarned = points
        });
    }

    private void FinishAttempt(Player player, Attempt attempt)
    {
        attempt.IsFinished = true;
        if (!attempt.IsExam)
        {
            return;
        }

        attempt.Passed = attempt.Score >= GameRules.ExamPassScore;
        if (attempt.Passed)
        {
            db.Certificates.Add(new Certificate { PlayerId = player.Id, CourseId = attempt.CourseId, Week = player.Week });
        }
    }

    private Task<Attempt?> FindAttemptAsync(Player player, int attemptId) =>
        db.Attempts
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.Id == attemptId && a.PlayerId == player.Id);

    private Task<Enrollment?> FindEnrollmentAsync(Player player, Course course) =>
        db.Enrollments.FirstOrDefaultAsync(e => e.PlayerId == player.Id && e.CourseId == course.Id);

    private async Task<bool> IsUnlockedAsync(Player player, Course course)
    {
        if (course.Level == Rank.Junior)
        {
            return true;
        }

        return await db.Certificates.AnyAsync(c =>
            c.PlayerId == player.Id
            && c.Course!.Career == course.Career
            && c.Course.Level == course.Level - 1);
    }
}
