namespace FastLane.Web.Services;

// Outcome of a game action. Error is a message that can be shown to the player.
public record GameResult(string? Error = null)
{
    public bool Succeeded => Error == null;

    public static GameResult Ok() => new();
    public static GameResult Fail(string error) => new(error);
}

// Outcome of a game action that also returns a value when it succeeds.
public record GameResult<T>(T? Value, string? Error = null)
{
    public bool Succeeded => Error == null;

    public static GameResult<T> Ok(T value) => new(value);
    public static GameResult<T> Fail(string error) => new(default, error);
}
