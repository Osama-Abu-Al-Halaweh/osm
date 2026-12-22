using Laqeetha.Web.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers.Api;

// Notification endpoints (FR-21). Thin controller: the rules are in NotificationService.
// Students only: an Officer gets 403 on every endpoint. Anti-forgery is checked for POST by the global filter (Program.cs).
[ApiController]
[Route("api/notifications")]
[Authorize(Policy = Policies.StudentOnly)]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // EP-23: GET /api/notifications -> 200 { items, unreadCount }, the caller's notifications newest first.
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        return Ok(await _notificationService.GetMyNotificationsAsync());
    }

    // EP-24: GET /api/notifications/unread-count -> 200 { unreadCount }.
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        return Ok(await _notificationService.GetUnreadCountAsync());
    }

    // EP-25: POST /api/notifications/{id}/read (no body) -> 200 with the notification, isRead true.
    // 404 missing, 403 another Student's notification (checked in the service).
    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        return Ok(await _notificationService.MarkAsReadAsync(id));
    }
}
