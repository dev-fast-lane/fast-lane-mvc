namespace FastLane.Web.Models;

// Numbers that define the MVP game rules, kept in one place.
public static class GameRules
{
    public const int StartMoney = 200;
    public const int HoursPerWeek = 40;

    public const int QuestionsPerSession = 5;
    public const int PracticeHours = 2;
    public const int PracticeAnswersForExam = 10;

    public const int ExamHours = 4;
    public const int ExamPassScore = 4;
    public const int RetakeFeePercent = 50;

    public const int ShiftHours = 6;
    public const int PointsPerCorrectAnswer = 10;

    public static int RetakeFee(Course course) => course.Fee * RetakeFeePercent / 100;
}
