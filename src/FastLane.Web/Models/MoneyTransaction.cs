namespace FastLane.Web.Models;

// One change to a player's money, so every payout can be checked afterwards.
// Reason is "help:{buildingId}" or "exam:{buildingId}". An exam attempt is always logged
// (Amount 0 when it paid nothing); it also closes the school's reward cycle.
public class MoneyTransaction
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Player? Player { get; set; }
}
