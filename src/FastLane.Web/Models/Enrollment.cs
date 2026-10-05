namespace FastLane.Web.Models;

// Created when a player pays the fee for a course (unique PlayerId + CourseId).
public class Enrollment
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int CourseId { get; set; }
    public int Week { get; set; }

    // Counts towards GameRules.PracticeAnswersForExam
    public int CorrectPracticeAnswers { get; set; }

    public Player? Player { get; set; }
    public Course? Course { get; set; }
}
