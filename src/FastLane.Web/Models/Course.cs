using System.ComponentModel.DataAnnotations;

namespace FastLane.Web.Models;

// One level of a track. TrackId + Level is unique (see ApplicationDbContext).
public class Course
{
    public int Id { get; set; }

    public int TrackId { get; set; }
    public Track? Track { get; set; }

    public CourseLevel Level { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    // Enrollment fee in game money
    [Range(0, 10000)]
    public int Fee { get; set; }

    public List<Question> Questions { get; set; } = [];
}
