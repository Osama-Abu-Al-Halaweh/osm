using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Unit;

// TT-06: NotificationFactory builds the three notification types; NotificationMessages gives the fixed texts.
public class NotificationFactoryTests
{
    private readonly TestTimeProvider _clock = new();
    private readonly Claim _claim = new() { ClaimId = 15, ClaimantId = 7, FoundItemId = 3 };

    public NotificationFactoryTests()
    {
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 21, 9, 30, 0, TimeSpan.Zero));
    }

    [Theory]
    [InlineData(NotificationType.ClaimApproved)]
    [InlineData(NotificationType.ClaimRejected)]
    [InlineData(NotificationType.ClaimClosed)]
    public void Create_BuildsAnUnreadNotificationForTheClaimant(string type)
    {
        var factory = new NotificationFactory(_clock);

        var notification = factory.Create(_claim, type);

        Assert.Equal(7, notification.RecipientId);
        Assert.Equal(15, notification.ClaimId);
        Assert.Equal(type, notification.Type);
        Assert.False(notification.IsRead);
        Assert.Equal(new DateTime(2026, 12, 21, 9, 30, 0, DateTimeKind.Utc), notification.CreatedAt);
    }

    [Fact]
    public void Create_UnknownType_Throws()
    {
        var factory = new NotificationFactory(_clock);

        Assert.Throws<ArgumentException>(() => factory.Create(_claim, "ClaimDeleted"));
    }

    [Theory]
    [InlineData(NotificationType.ClaimApproved, NotificationMessages.ClaimApproved)]
    [InlineData(NotificationType.ClaimRejected, NotificationMessages.ClaimRejected)]
    [InlineData(NotificationType.ClaimClosed, NotificationMessages.ClaimClosed)]
    public void Messages_GiveTheFixedTextOfEachType(string type, string expected)
    {
        Assert.Equal(expected, NotificationMessages.For(type));
    }

    [Fact]
    public void Messages_AreDifferent_AndTheRejectionMessageIsFixed()
    {
        var texts = new[]
        {
            NotificationMessages.For(NotificationType.ClaimApproved),
            NotificationMessages.For(NotificationType.ClaimRejected),
            NotificationMessages.For(NotificationType.ClaimClosed)
        };

        Assert.Equal(3, texts.Distinct().Count());
        Assert.StartsWith("Your claim was rejected", NotificationMessages.ClaimRejected);
    }

    [Fact]
    public void Messages_UnknownType_Throws()
    {
        Assert.Throws<ArgumentException>(() => NotificationMessages.For("ClaimDeleted"));
    }
}
