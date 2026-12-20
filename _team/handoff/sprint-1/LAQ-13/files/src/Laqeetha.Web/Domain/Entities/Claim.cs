namespace Laqeetha.Web.Domain.Entities;

// A student's ownership claim on a found item.
public class Claim
{
    public int ClaimId { get; set; }
    public int FoundItemId { get; set; }                        // FK -> FoundItem
    public int ClaimantId { get; set; }                         // FK -> User (student)
    public string ProofDetails { get; set; } = string.Empty;    // max 2000
    public string Status { get; set; } = ClaimStatus.Pending;
    public DateTime CreatedAt { get; set; }                     // UTC
    public int? ReviewedById { get; set; }                      // FK -> User (officer)
    public DateTime? ReviewedAt { get; set; }                   // UTC

    // Navigation properties
    public FoundItem? FoundItem { get; set; }
    public User? Claimant { get; set; }
    public User? ReviewedBy { get; set; }
    public Handover? Handover { get; set; }
    public Notification? Notification { get; set; }
}
