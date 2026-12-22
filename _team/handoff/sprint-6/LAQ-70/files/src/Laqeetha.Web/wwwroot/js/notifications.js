// Notifications page for Students (PG-09, US-22).
// AC-1: the caller's notifications newest first, with the unread count (EP-23).
// AC-2: "Mark as read" (EP-25) shows the notification as read and the count decreases (also in the navigation bar).
// AC-3: read notifications stay in the list (the history).
// The counter in the navigation bar is updated with unreadCounter.set(...): no second call to EP-24.
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const page = document.getElementById("notifications-page");
    const loading = document.getElementById("loading");
    const summary = document.getElementById("unread-summary");
    const list = document.getElementById("notifications-list");
    const empty = document.getElementById("notifications-empty");

    // A short title for each notification type (the full fixed message comes from the API).
    const titles = {
        ClaimApproved: "Claim approved",
        ClaimRejected: "Claim rejected",
        ClaimClosed: "Claim closed"
    };

    let unreadCount = 0;

    async function loadNotifications() {
        const result = await api.get("/api/notifications");
        loading.hidden = true;
        if (!result.ok) {
            api.showMessage(page, result.error.message, "error");
            return;
        }

        unreadCount = result.data.unreadCount;
        showCount();

        list.replaceChildren();
        result.data.items.forEach(function (notification) {
            list.appendChild(buildItem(notification));
        });
        list.hidden = result.data.items.length === 0;
        empty.hidden = result.data.items.length > 0;
    }

    // One notification as a list item. Unread ones get a "Mark as read" button.
    function buildItem(notification) {
        const item = document.createElement("li");
        item.className = notification.isRead ? "notification notification-read" : "notification notification-unread";

        const title = document.createElement("h2");
        api.setText(title, titles[notification.type] || notification.type);

        const message = document.createElement("p");
        api.setText(message, notification.message);

        const details = document.createElement("p");
        details.className = "notification-details";
        api.setText(details, new Date(notification.createdAt).toLocaleString() + " - "
            + (notification.isRead ? "Read" : "Unread"));

        item.append(title, message, details);

        if (!notification.isRead) {
            const button = document.createElement("button");
            button.type = "button";
            button.className = "btn btn-small";
            button.textContent = "Mark as read";
            button.addEventListener("click", function () {
                markAsRead(notification, item, button);
            });
            item.appendChild(button);
        }

        return item;
    }

    // AC-2 / AC-3: the notification is replaced by its read version (it stays in the list) and the count goes down.
    async function markAsRead(notification, item, button) {
        button.disabled = true;
        const result = await api.post("/api/notifications/" + notification.id + "/read");
        if (!result.ok) {
            button.disabled = false;
            api.showMessage(page, result.error.message, "error");
            return;
        }

        item.replaceWith(buildItem(result.data));
        unreadCount = Math.max(0, unreadCount - 1);
        showCount();
    }

    // The count on this page and in the navigation bar.
    function showCount() {
        api.setText(summary, unreadCount === 1
            ? "You have 1 unread notification."
            : "You have " + unreadCount + " unread notifications.");
        unreadCounter.set(unreadCount);
    }

    loadNotifications();
})();
