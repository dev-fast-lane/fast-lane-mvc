namespace FastLane.Web.ViewModels;

// What the character screen (front page panel) shows.
// Housing and weekly time are placeholders until the game tracks them.
public class CharacterViewModel
{
    public string PlayerName { get; set; } = string.Empty;
    public List<SchoolRow> Schools { get; set; } = [];

    public string HousingName { get; set; } = "Student Dorm";
    public string HousingImage { get; set; } = "housing_student_dorm";
    public string RentText { get; set; } = "150 gull / uke";
    public string BonusText { get; set; } = "±0 t";
    public int HoursTotal { get; set; } = 40;
    public int HoursUsed { get; set; } = 22;
    public int Week { get; set; } = 1;
}

// One school with the player's rank in it (RankText is "LÅST" when it is not available yet)
public record SchoolRow(string Name, string ImageId, string Accent, string RankText);
