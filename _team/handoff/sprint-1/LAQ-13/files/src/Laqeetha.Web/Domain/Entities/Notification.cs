namespace Laqeetha.Web.Domain.Entities;

// An in-app notification sent to the claimant about their claim.
public class Notification
{
    public int NotificationId { get; set; }
    public int RecipientId { get; set; }                        // FK -> User
    public int ClaimId { get; set; }                            // FK -> Claim, unique
    public string Type { get; set; } = string.Empty;            // see NotificationType
    public bool IsRead { get; set; }                            // default false
    public DateTime CreatedAt { get; set; }                     // UTC

    // Navigation properties
    public User? Recipient { get; set; }
    public Claim? Claim { get; set; }
}
