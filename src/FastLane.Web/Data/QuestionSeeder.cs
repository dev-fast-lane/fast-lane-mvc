using System.Text.Json;
using System.Text.Json.Serialization;
using FastLane.Web.Data.Seed;
using FastLane.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Data;

// Reads Data/Seed/Questions/*.json at startup and adds the questions for every
// Career + Rank that has none in the database yet. Existing questions are never
// changed, so edits made by an admin are kept.
public class QuestionSeeder(
    ApplicationDbContext db,
    IWebHostEnvironment environment,
    ILogger<QuestionSeeder> logger)
{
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

        foreach (var file in Directory.GetFiles(folder, "*.json").Order())
        {
            var fileName = Path.GetFileName(file);
            var seed = await ReadFileAsync(file);
            if (seed == null || !Enum.IsDefined(seed.Career) || !Enum.IsDefined(seed.Rank))
            {
                logger.LogError("{File}: needs a valid career and rank, file skipped", fileName);
                continue;
            }

            var alreadySeeded = await db.Questions.AnyAsync(q => q.Career == seed.Career && q.Rank == seed.Rank);
            if (alreadySeeded)
            {
                continue;
            }

            var added = AddQuestions(seed, fileName);
            logger.LogInformation("Seeded {Count} questions for {Career} {Rank} from {File}",
                added, seed.Career, seed.Rank, fileName);
        }

        await db.SaveChangesAsync();
    }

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
