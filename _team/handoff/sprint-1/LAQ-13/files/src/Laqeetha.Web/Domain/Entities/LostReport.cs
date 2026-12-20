namespace Laqeetha.Web.Domain.Entities;

// An item a student reports as lost.
public class LostReport
{
    public int LostReportId { get; set; }
    public int OwnerId { get; set; }                            // FK -> User
    public string ItemName { get; set; } = string.Empty;        // max 100
    public string Description { get; set; } = string.Empty;     // max 1000
    public string Location { get; set; } = string.Empty;        // max 100
    public DateOnly DateLost { get; set; }
    public string Status { get; set; } = LostReportStatus.Open;
    public DateTime CreatedAt { get; set; }                     // UTC

    // Navigation property
    public User? Owner { get; set; }
}
