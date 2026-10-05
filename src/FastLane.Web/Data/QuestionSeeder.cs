using System.Text.Json;
using System.Text.Json.Serialization;
using FastLane.Web.Data.Seed;
using FastLane.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Data;

// Runs at startup (see Program.cs) and adds questions from Data/Seed/Questions/*.json.
// One file holds all questions for one Career + Rank. A pair that already has questions
// in the database is skipped, so restarting the app does not add duplicates.
// Invalid files or questions are logged and skipped instead of stopping the app.
public class QuestionSeeder(
    ApplicationDbContext db,
    IWebHostEnvironment environment,
    ILogger<QuestionSeeder> logger)
{
    // Lets the files use "Frontend"/"Junior" for the enums and any casing for property names
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task SeedAsync()
    {
        var folder = Path.Combine(environment.ContentRootPath, "Data", "Seed", "Questions");
        if (!Directory.Exists(folder))
        {
            logger.LogWarning("Seed folder {Folder} was not found, no questions added", folder);
            return;
        }

        // Career + Rank pairs that already have questions in the database
        var seeded = (await db.Questions.Select(q => new { q.Career, q.Rank }).Distinct().ToListAsync())
            .Select(q => (q.Career, q.Rank))
            .ToHashSet();

        // Pairs added from a file in this run, so a second file for the same pair is not added too
        var addedNow = new HashSet<(Career, Rank)>();

        foreach (var file in Directory.GetFiles(folder, "*.json").Order())
        {
            var fileName = Path.GetFileName(file);
            var seed = await ReadFileAsync(file);
            if (seed == null || !Enum.IsDefined(seed.Career) || !Enum.IsDefined(seed.Rank))
            {
                logger.LogError("{File}: needs a valid career and rank, file skipped", fileName);
                continue;
            }

            var pair = (seed.Career, seed.Rank);
            if (seeded.Contains(pair))
            {
                continue;
            }

            if (!addedNow.Add(pair))
            {
                logger.LogWarning("{File}: {Career} {Rank} was already added from another file, file skipped",
                    fileName, seed.Career, seed.Rank);
                continue;
            }

            var added = AddQuestions(seed, fileName);
            logger.LogInformation("Seeded {Count} questions for {Career} {Rank} from {File}",
                added, seed.Career, seed.Rank, fileName);
        }

        await db.SaveChangesAsync();
    }

    // Returns null if the file is not valid JSON
    private async Task<QuestionFile?> ReadFileAsync(string file)
    {
        try
        {
            await using var stream = File.OpenRead(file);
            return await JsonSerializer.DeserializeAsync<QuestionFile>(stream, JsonOptions);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Seed file {File} is not valid JSON and was skipped", Path.GetFileName(file));
            return null;
        }
    }

    // Returns how many questions were valid and added
    private int AddQuestions(QuestionFile seed, string fileName)
    {
        var added = 0;
        foreach (var q in seed.Questions)
        {
            if (string.IsNullOrWhiteSpace(q.Text) || string.IsNullOrWhiteSpace(q.Explanation))
            {
                logger.LogError("{File}: a question without text or explanation was skipped", fileName);
                continue;
            }

            if (!QuestionRules.HasValidOptions(q.Options, q.CorrectIndex))
            {
                logger.LogError("{File}: question \"{Question}\" skipped. {Rule}",
                    fileName, q.Text, QuestionRules.OptionsErrorMessage);
                continue;
            }

            db.Questions.Add(new Question
            {
                Career = seed.Career,
                Rank = seed.Rank,
                Text = q.Text,
                CodeSnippet = q.CodeSnippet,
                Options = q.Options,
                CorrectIndex = q.CorrectIndex,
                Explanation = q.Explanation
            });
            added++;
        }
        return added;
    }
}
