namespace Laqeetha.Web.Business.DTOs;

// The Notification shape: { id, claimId, type, message, isRead, createdAt }.
// message is NOT stored: it is the fixed text of the type from NotificationMessages (API-D6).
public class NotificationResponse
{
    public int Id { get; set; }

    public int ClaimId { get; set; }

    public string Type { get; set; } = string.Empty;       // ClaimApproved, ClaimRejected or ClaimClosed

    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }                // ISO 8601 UTC, for example "2026-12-23T10:15:00Z"
}
