using System.Net;

namespace Laqeetha.Tests.Integration;

// US-22: the Notifications page (PG-09) and the unread counter in the navigation bar (PG-16).
public class NotificationsPageTests : IntegrationTestBase
{
    private const string CounterScript = "src=\"/js/unread-counter.js";

    public NotificationsPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static int Count(string text, string part)
    {
        return text.Split(part).Length - 1;
    }

    [Fact]
    public async Task Student_NotificationsPage_HasTheListPlaces_AndItsScript()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync("/Notifications");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"notifications-page\"", html);
        Assert.Contains("id=\"unread-summary\"", html);
        Assert.Contains("<ul id=\"notifications-list\" class=\"notification-list\" hidden></ul>", html);
        Assert.Contains("id=\"notifications-empty\"", html);
        Assert.Contains("src=\"/js/notifications.js", html);
    }

    // The counter script is in the layout for Students only.
    [Fact]
    public async Task CounterScript_IsOnStudentPagesOnly()
    {
        var anonymousHtml = await AuthenticationHelper.CreateClient(Factory).GetStringAsync("/");
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);
        var studentHtml = await student.GetStringAsync("/Claims/My");
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var officerHtml = await officer.GetStringAsync("/Claims/Review");

        Assert.Equal(1, Count(studentHtml, CounterScript));
        Assert.Contains("id=\"unread-count\"", studentHtml);
        Assert.DoesNotContain(CounterScript, officerHtml);
        Assert.DoesNotContain(CounterScript, anonymousHtml);
    }

    // Exactly ONE call to EP-24 per page load and no timers; the badge text is set as text only.
    [Fact]
    public async Task CounterScript_CallsEP24ExactlyOnce_WithoutTimers()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var script = await student.GetStringAsync("/js/unread-counter.js");

        Assert.Equal(1, Count(script, "api.get("));
        Assert.Equal(1, Count(script, "\"/api/notifications/unread-count\""));
        Assert.DoesNotContain("setInterval", script);
        Assert.DoesNotContain("setTimeout", script);
        Assert.DoesNotContain("innerHTML", script);
        Assert.Contains("return { set: set };", script);
    }

    // AC-1..AC-3: the page uses EP-23 and EP-25 and updates the badge itself, never calling EP-24 again.
    [Fact]
    public async Task PageScript_UsesEP23AndEP25_AndUpdatesTheCounterWithoutEP24()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var script = await student.GetStringAsync("/js/notifications.js");

        Assert.Contains("api.get(\"/api/notifications\")", script);
        Assert.Contains("api.post(\"/api/notifications/\" + notification.id + \"/read\")", script);
        Assert.Contains("item.replaceWith(buildItem(result.data));", script);
        Assert.Contains("unreadCounter.set(unreadCount);", script);
        Assert.DoesNotContain("unread-count", script);
        Assert.DoesNotContain("setInterval", script);
        Assert.DoesNotContain("setTimeout", script);
        Assert.DoesNotContain("innerHTML", script);
    }

    [Fact]
    public async Task Anonymous_RedirectsToLogin()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync("/Notifications");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task Officer_RedirectsToAccessDenied()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/Notifications");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
