namespace Laqeetha.Web.Business.DTOs;

// The LostReport shape: { id, itemName, description, location, dateLost, status, createdAt }.
public class LostReportResponse
{
    public int Id { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateOnly DateLost { get; set; }        // "YYYY-MM-DD"

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }       // ISO 8601 UTC, for example "2026-12-21T09:30:00Z"
}
