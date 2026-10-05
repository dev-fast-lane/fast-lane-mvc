using System.Text.Json;
using System.Text.Json.Serialization;
using FastLane.Web.Data.Seed;
using FastLane.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Data;

// Runs at startup: applies migrations, then adds roles, the admin user,
// courses with questions (from Data/Seed/Courses/*.json) and jobs if they are missing.
public class DatabaseSeeder(
    ApplicationDbContext db,
    RoleManager<IdentityRole> roleManager,
    UserManager<IdentityUser> userManager,
    IConfiguration configuration,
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
        await db.Database.MigrateAsync();

        await SeedRolesAsync();
        await SeedAdminAsync();
        await SeedCoursesAsync();
        await SeedJobsAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    // The admin login comes from configuration (appsettings.Development.json or user secrets)
    private async Task SeedAdminAsync()
    {
        var email = configuration["AdminUser:Email"];
        var password = configuration["AdminUser:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("AdminUser:Email/Password is not configured, no admin user created");
            return;
        }

        if (await userManager.FindByEmailAsync(email) != null)
        {
            return;
        }

        var admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            logger.LogError("Could not create admin user: {Errors}",
                string.Join(" ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(admin, Roles.Admin);
        logger.LogInformation("Created admin user {Email}", email);
    }

    // Each file is one course. A course that already exists is left alone,
    // so changes made by an admin are kept.
    private async Task SeedCoursesAsync()
    {
        var folder = Path.Combine(environment.ContentRootPath, "Data", "Seed", "Courses");
        if (!Directory.Exists(folder))
        {
            logger.LogWarning("Seed folder {Folder} was not found, no courses added", folder);
            return;
        }

        var existing = (await db.Courses.Select(c => new { c.Career, c.Level }).ToListAsync())
            .Select(c => (c.Career, c.Level))
            .ToHashSet();

        foreach (var file in Directory.GetFiles(folder, "*.json").Order())
        {
            var fileName = Path.GetFileName(file);
            var seed = await ReadCourseFileAsync(file);
            if (seed == null || !IsValidCourse(seed, fileName))
            {
                continue;
            }

            // Add returns false when the course is already in the database or in an earlier file
            if (existing.Add((seed.Career, seed.Level)))
            {
                AddCourse(seed, fileName);
            }
        }

        await db.SaveChangesAsync();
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

    private bool IsValidCourse(CourseSeed seed, string fileName)
    {
        if (string.IsNullOrWhiteSpace(seed.Title) || seed.Fee < 0
            || !Enum.IsDefined(seed.Career) || !Enum.IsDefined(seed.Level))
        {
            logger.LogError("{File}: career, level, title and a fee of 0 or more are required, file skipped", fileName);
            return false;
        }
        return true;
    }

    private void AddCourse(CourseSeed seed, string fileName)
    {
        db.Courses.Add(new Course
        {
            Career = seed.Career,
            Level = seed.Level,
            Title = seed.Title,
            Description = seed.Description,
            Fee = seed.Fee
        });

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
                Level = seed.Level,
                Text = q.Text,
                CodeSnippet = q.CodeSnippet,
                Options = q.Options,
                CorrectIndex = q.CorrectIndex,
                Explanation = q.Explanation,
                IsExamQuestion = q.IsExamQuestion
            });
        }

        var practice = seed.Questions.Count(q => !q.IsExamQuestion);
        var exam = seed.Questions.Count(q => q.IsExamQuestion);
        if (practice < GameRules.QuestionsPerSession || exam < GameRules.QuestionsPerSession)
        {
            logger.LogWarning("{File}: sessions use {Count} questions, but the file has {Practice} practice and {Exam} exam questions",
                fileName, GameRules.QuestionsPerSession, practice, exam);
        }

        logger.LogInformation("Seeded course {Career} {Level} from {File}", seed.Career, seed.Level, fileName);
    }

    private async Task SeedJobsAsync()
    {
        if (await db.Jobs.AnyAsync())
        {
            return;
        }

        db.Jobs.AddRange(JobSeed.Jobs);
        await db.SaveChangesAsync();
    }
}
