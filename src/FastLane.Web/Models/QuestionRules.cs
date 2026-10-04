namespace FastLane.Web.Models;

// Rules for answer options, shared by the seeder and the admin question form
public static class QuestionRules
{
    public const int MinOptions = 2;
    public const int MaxOptions = 6;

    public const string OptionsErrorMessage =
        "A question needs 2-6 answer options and exactly one correct answer.";

    public static bool HasValidOptions(int optionCount, int correctCount) =>
        optionCount >= MinOptions && optionCount <= MaxOptions && correctCount == 1;
}
