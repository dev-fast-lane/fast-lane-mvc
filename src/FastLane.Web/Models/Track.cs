using System.ComponentModel.DataAnnotations;

namespace FastLane.Web.Models;

// A school in the town (Frontend, Backend, Database) with one course per level
public class Track
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public List<Course> Courses { get; set; } = [];
}
