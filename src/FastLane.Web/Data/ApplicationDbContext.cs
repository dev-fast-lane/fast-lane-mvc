using FastLane.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Data;

// The app's database. Inherits the Identity tables (AspNetUsers, AspNetRoles, ...)
// and adds the game tables below. Each DbSet is one table.
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<CareerProgress> CareerProgress => Set<CareerProgress>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<MoneyTransaction> MoneyTransactions => Set<MoneyTransaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity needs its own table setup, so this must run first.
        base.OnModelCreating(builder);

        // One progress row per player per career.
        builder.Entity<CareerProgress>()
            .HasKey(cp => new { cp.PlayerId, cp.Career });

        // Questions are not seeded here but by QuestionSeeder at startup (Data/Seed/Questions/*.json)
    }
}
