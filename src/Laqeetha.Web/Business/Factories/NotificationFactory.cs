using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Factories;

// Builds a Notification from a Claim and its outcome. The text is NOT stored (API-D6):
// it is derived from the type by NotificationMessages when the notification is shown.
public class NotificationFactory : INotificationFactory
{
    private readonly TimeProvider _clock;

    public NotificationFactory(TimeProvider clock)
    {
        _clock = clock;
    }

    public Notification Create(Claim claim, string type)
    {
        if (type != NotificationType.ClaimApproved
            && type != NotificationType.ClaimRejected
            && type != NotificationType.ClaimClosed)
        {
            throw new ArgumentException($"Unknown notification type '{type}'.", nameof(type));
        }

        return new Notification
        {
            RecipientId = claim.ClaimantId,              // the Student who made the claim
            ClaimId = claim.ClaimId,
            Type = type,
            IsRead = false,
            CreatedAt = _clock.GetUtcNow().UtcDateTime   // UTC, from the controllable clock
        };
    }
}
