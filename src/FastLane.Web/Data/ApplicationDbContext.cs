using FastLane.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FastLane.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<CareerProgress> CareerProgress => Set<CareerProgress>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Attempt> Attempts => Set<Attempt>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<Job> Jobs => Set<Job>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity needs its own table setup, so this must run first.
        base.OnModelCreating(builder);

        // One progress row per player per career.
        builder.Entity<CareerProgress>()
            .HasKey(cp => new { cp.PlayerId, cp.Career });

        // One course per career and level.
        builder.Entity<Course>()
            .HasIndex(c => new { c.Career, c.Level })
            .IsUnique();

        // Each Identity user has at most one player.
        builder.Entity<Player>()
            .HasOne<IdentityUser>()
            .WithOne()
            .HasForeignKey<Player>(p => p.UserId);
        builder.Entity<Player>()
            .HasIndex(p => p.UserId)
            .IsUnique();

        // Losing a job row should not delete the player.
        builder.Entity<Player>()
            .HasOne(p => p.Job)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Enrollment>()
            .HasIndex(e => new { e.PlayerId, e.CourseId })
            .IsUnique();

        builder.Entity<Certificate>()
            .HasIndex(c => new { c.PlayerId, c.CourseId })
            .IsUnique();
    }
}
