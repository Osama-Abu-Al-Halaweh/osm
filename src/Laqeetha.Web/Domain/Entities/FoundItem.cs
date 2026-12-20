namespace Laqeetha.Web.Domain.Entities;

// An item held by Security after it was found on campus.
public class FoundItem
{
    public int FoundItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;        // max 100
    public string Description { get; set; } = string.Empty;     // max 1000
    public string Location { get; set; } = string.Empty;        // max 100
    public DateOnly DateFound { get; set; }
    public string Status { get; set; } = FoundItemStatus.Available;
    public DateTime CreatedAt { get; set; }                     // UTC

    // Navigation property
    public ICollection<Claim> Claims { get; set; } = new List<Claim>();
}
