namespace FastLane.Web.Models;

// Data for Views/Shared/Error.cshtml.
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    // HTTP status code (e.g. 404), or null for an unhandled exception
    public int? StatusCode { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public bool IsNotFound => StatusCode == 404;
}
