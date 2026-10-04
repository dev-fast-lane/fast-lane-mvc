using System.ComponentModel.DataAnnotations;

namespace FastLane.Web.Models;

// A multiple choice question. Practice questions show the explanation right after
// answering; exam questions are drawn at random for the exam.
public class Question
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required, StringLength(500)]
    public string Text { get; set; } = string.Empty;

    // Optional code shown under the question in a <pre> block
    [StringLength(2000)]
    public string? CodeSnippet { get; set; }

    [Required, StringLength(1000)]
    public string Explanation { get; set; } = string.Empty;

    public bool IsExamQuestion { get; set; }

    public List<AnswerOption> Options { get; set; } = [];
}
