using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-21 rules with a mocked repository: own list with the unread count, the count, mark as read (404 -> 403).
public class NotificationServiceTests
{
    private readonly Mock<INotificationRepository> _notifications = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    public NotificationServiceTests()
    {
        _currentUser.Setup(u => u.UserId).Returns(12);
        _currentUser.Setup(u => u.IsStudent).Returns(true);
    }

    private NotificationService CreateService()
    {
        return new NotificationService(_notifications.Object, _unitOfWork.Object, _currentUser.Object);
    }

    private static Notification NewNotification(int id, int recipientId, string type, bool isRead)
    {
        return new Notification
        {
            NotificationId = id,
            RecipientId = recipientId,
            ClaimId = 100 + id,
            Type = type,
            IsRead = isRead,
            CreatedAt = new DateTime(2026, 12, 23, 9, 0, 0)
        };
    }

    [Fact]
    public async Task List_UsesTheCallersId_KeepsTheOrder_AndCountsUnread()
    {
        _notifications.Setup(r => r.GetByRecipientAsync(12)).ReturnsAsync(new List<Notification>
        {
            NewNotification(3, 12, NotificationType.ClaimClosed, false),
            NewNotification(2, 12, NotificationType.ClaimRejected, false),
            NewNotification(1, 12, NotificationType.ClaimApproved, true)
        });

        var response = await CreateService().GetMyNotificationsAsync();

        Assert.Equal(new[] { 3, 2, 1 }, response.Items.Select(i => i.Id).ToArray());
        Assert.Equal(2, response.UnreadCount);
        Assert.Equal(NotificationMessages.ClaimClosed, response.Items[0].Message);
        Assert.Equal(DateTimeKind.Utc, response.Items[0].CreatedAt.Kind);
        _notifications.Verify(r => r.GetByRecipientAsync(12), Times.Once);
    }

    [Fact]
    public async Task UnreadCount_UsesTheCountQueryForTheCaller()
    {
        _notifications.Setup(r => r.CountUnreadAsync(12)).ReturnsAsync(4);

        var response = await CreateService().GetUnreadCountAsync();

        Assert.Equal(4, response.UnreadCount);
    }

    [Fact]
    public async Task MarkAsRead_Own_SetsIsReadAndSaves_WithoutDeleting()
    {
        var notification = NewNotification(5, 12, NotificationType.ClaimRejected, false);
        _notifications.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(notification);

        var response = await CreateService().MarkAsReadAsync(5);

        Assert.True(notification.IsRead);
        Assert.True(response.IsRead);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task MarkAsRead_AlreadyRead_DoesNotSaveAgain()
    {
        _notifications.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(NewNotification(5, 12, NotificationType.ClaimRejected, true));

        var response = await CreateService().MarkAsReadAsync(5);

        Assert.True(response.IsRead);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task MarkAsRead_Missing_Throws404()
    {
        _notifications.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((Notification?)null);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().MarkAsReadAsync(5));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
    }

    [Fact]
    public async Task MarkAsRead_AnotherStudents_Throws403_AndChangesNothing()
    {
        var notification = NewNotification(5, 99, NotificationType.ClaimRejected, false);
        _notifications.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(notification);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().MarkAsReadAsync(5));

        Assert.Equal(ErrorCodes.Forbidden, error.Code);
        Assert.False(notification.IsRead);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
