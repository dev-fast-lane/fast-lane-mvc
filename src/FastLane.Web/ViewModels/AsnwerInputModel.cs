using System.ComponentModel.DataAnnotations;

namespace FastLane.Web.ViewModels;

// What the answer form posts. Validated on the server, since a POST can be sent by hand.
public class AnswerInputModel
{
    [Required]
    public int? QuestionId { get; set; }

    [Required(ErrorMessage = "Choose an answer.")]
    [Range(0, 5)]
    public int? ChosenIndex { get; set; }

    [Required]
    public string BuildingId { get; set; } = string.Empty;
}