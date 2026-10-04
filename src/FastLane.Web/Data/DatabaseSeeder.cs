using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using FastLane.Web.Data.Seed;
using FastLane.Web.Models;

namespace FastLane.Web.Data;

// Fills an empty database with tracks, courses and questions from the
// JSON files in Data/Seed/Courses (one file per course).
public class DatabaseSeeder(
    ApplicationDbContext db,
    IWebHostEnvironment environment,
    ILogger<DatabaseSeeder> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task SeedAsync()
    {
        try
        {
            // Only seed the first time, so courses edited by an admin are kept
            if (await db.Courses.AnyAsync())
            {
                return;
            }
        }
        catch (SqliteException ex)
        {
            logger.LogError(ex, "Could not read courses. Run 'dotnet ef database update' to create the tables.");
            return;
        }

        var folder = Path.Combine(environment.ContentRootPath, "Data", "Seed", "Courses");
        if (!Directory.Exists(folder))
        {
            logger.LogWarning("Seed folder {Folder} was not found, no courses added", folder);
            return;
        }

        var tracks = await db.Tracks.ToDictionaryAsync(t => t.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.GetFiles(folder, "*.json").Order())
        {
            var seed = await ReadCourseFileAsync(file);
            if (seed != null)
            {
                AddCourse(seed, Path.GetFileName(file), tracks);
            }
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} courses", db.Courses.Local.Count);
    }

    private async Task<CourseSeed?> ReadCourseFileAsync(string file)
    {
        try
        {
            await using var stream = File.OpenRead(file);
            return await JsonSerializer.DeserializeAsync<CourseSeed>(stream, JsonOptions);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Seed file {File} is not valid JSON and was skipped", Path.GetFileName(file));
            return null;
        }
    }

    private void AddCourse(CourseSeed seed, string fileName, Dictionary<string, Track> tracks)
    {
        if (string.IsNullOrWhiteSpace(seed.Track) || string.IsNullOrWhiteSpace(seed.Title)
            || !Enum.IsDefined(seed.Level))
        {
            logger.LogError("{File}: track, level and title are required, file skipped", fileName);
            return;
        }

        if (!tracks.TryGetValue(seed.Track, out var track))
        {
            track = new Track { Name = seed.Track };
            tracks[seed.Track] = track;
            db.Tracks.Add(track);
        }

        // TrackId + Level must be unique, so two files for the same course is an error
        if (track.Courses.Any(c => c.Level == seed.Level))
        {
            logger.LogWarning("{File}: {Track} {Level} already exists, file skipped", fileName, seed.Track, seed.Level);
            return;
        }

        var course = new Course
        {
            Level = seed.Level,
            Title = seed.Title,
            Description = seed.Description,
            Fee = seed.Fee
        };

        foreach (var q in seed.Questions)
        {
            if (string.IsNullOrWhiteSpace(q.Text) || string.IsNullOrWhiteSpace(q.Explanation))
            {
                logger.LogError("{File}: a question without text or explanation was skipped", fileName);
                continue;
            }

            var correctCount = q.Options.Count(o => o.IsCorrect);
            if (!QuestionRules.HasValidOptions(q.Options.Count, correctCount))
            {
                logger.LogError("{File}: question \"{Question}\" skipped. {Rule}",
                    fileName, q.Text, QuestionRules.OptionsErrorMessage);
                continue;
            }

            course.Questions.Add(new Question
            {
                Text = q.Text,
                CodeSnippet = q.CodeSnippet,
                Explanation = q.Explanation,
                IsExamQuestion = q.IsExamQuestion,
                Options = q.Options
                    .Select(o => new AnswerOption { Text = o.Text, IsCorrect = o.IsCorrect })
                    .ToList()
            });
        }

        track.Courses.Add(course);
    }
}
