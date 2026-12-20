using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Factories;

// Factory pattern: the one place that builds Notification entities.
// Services ask for INotificationFactory (dependency injection) instead of filling Notification fields themselves.
public interface INotificationFactory
{
    // Builds the notification for the claimant of the claim.
    // type: NotificationType.ClaimApproved, NotificationType.ClaimRejected or NotificationType.ClaimClosed.
    Notification Create(Claim claim, string type);
}
