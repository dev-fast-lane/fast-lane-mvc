using System.ComponentModel.DataAnnotations;
using FastLane.Web.Models;

namespace FastLane.Web.ViewModels;

// Posted when the player answers a question in a practice session or exam.
public class AnswerInputModel
{
    [Required]
    public int AttemptId { get; set; }

    // Must be the question the attempt is on, so a refresh or old tab cannot answer twice
    [Required]
    public int QuestionId { get; set; }

    [Required(ErrorMessage = "Choose an answer.")]
    [Range(0, QuestionRules.MaxOptions - 1)]
    public int? ChosenIndex { get; set; }
}
