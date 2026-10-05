using System.ComponentModel.DataAnnotations;

namespace FastLane.Web.ViewModels;

// What the answer form posts. Validated on the server, since a POST can be sent by hand.
// The properties are nullable so a missing field becomes null and fails [Required],
// instead of silently becoming 0 (which is a valid option index).
public class AnswerInputModel
{
    [Required]
    public int? QuestionId { get; set; }

    // 0-based option index. A question has at most 6 options; the exact count is
    // checked against the question in GameController.Answer.
    [Required(ErrorMessage = "Choose an answer.")]
    [Range(0, 5)]
    public int? ChosenIndex { get; set; }

    // The school the player answered in, so the result is shown in the same building
    [Required]
    public string BuildingId { get; set; } = string.Empty;
}
