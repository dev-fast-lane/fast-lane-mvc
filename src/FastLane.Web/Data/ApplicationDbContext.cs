using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FastLane.Web.Models;

namespace FastLane.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity tables are configured by the base class
        base.OnModelCreating(builder);

        builder.Entity<Track>()
            .HasIndex(t => t.Name)
            .IsUnique();

        // Each track has only one course per level
        builder.Entity<Course>()
            .HasIndex(c => new { c.TrackId, c.Level })
            .IsUnique();
    }
}
