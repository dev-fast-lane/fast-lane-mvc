namespace FastLane.Web.Models;

// Validation rule for questions, shared by the seeder and (later) the admin form:
// 2-6 options, none empty, and CorrectIndex must point at one of them.
public static class QuestionRules
{
    public const int MinOptions = 2;
    public const int MaxOptions = 6;

    public const string OptionsErrorMessage =
        "A question needs 2-6 options and the correct index must point at one of them.";

    public static bool HasValidOptions(IReadOnlyCollection<string> options, int correctIndex) =>
        options.Count is >= MinOptions and <= MaxOptions
        && options.All(o => !string.IsNullOrWhiteSpace(o))
        && correctIndex >= 0 && correctIndex < options.Count;
}
