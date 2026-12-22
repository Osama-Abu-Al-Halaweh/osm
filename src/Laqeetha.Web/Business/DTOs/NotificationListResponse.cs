namespace Laqeetha.Web.Business.DTOs;

// EP-23 response: { "items": [ ... ], "unreadCount": 2 }. Items are newest first; no pagination (API-D7).
public class NotificationListResponse
{
    public List<NotificationResponse> Items { get; set; } = new();

    public int UnreadCount { get; set; }
}
