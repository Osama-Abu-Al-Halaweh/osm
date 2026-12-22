using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Factories;

// The fixed display text of each notification type (API-D6: texts are derived from the type, never stored).
// This is the only place where these texts are written.
public static class NotificationMessages
{
    public const string ClaimApproved =
        "Your claim was approved. Please visit the campus security office with your student card to collect your item.";

    // The fixed rejection message: the same text for every rejected claim.
    public const string ClaimRejected =
        "Your claim was rejected because the proof you gave was not enough to show that the item is yours. "
        + "You can visit the campus security office if you have questions.";

    // Sent when another Student's claim on the same item is approved (BR-15): this claim is Closed.
    public const string ClaimClosed =
        "Your claim was closed because another claim on this item was approved.";

    // The text for a notification type (for example to fill "message" in the notification response).
    public static string For(string type)
    {
        return type switch
        {
            NotificationType.ClaimApproved => ClaimApproved,
            NotificationType.ClaimRejected => ClaimRejected,
            NotificationType.ClaimClosed => ClaimClosed,
            _ => throw new ArgumentException($"Unknown notification type '{type}'.", nameof(type))
        };
    }
}
