using System.ComponentModel.DataAnnotations;

namespace FastLane.Web.Models;

public class AnswerOption
{
    public int Id { get; set; }

    public int QuestionId { get; set; }
    public Question? Question { get; set; }

    [Required, StringLength(200)]
    public string Text { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}
