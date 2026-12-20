namespace Laqeetha.Web.Business.Services;

// The campus calendar date. Rules such as "the date cannot be in the future" use the date in Palestine
// (Asia/Hebron time zone), not the UTC date: at 23:30 UTC it is already the next day on campus.
// The time comes from TimeProvider, so tests can set the clock. Timestamps (CreatedAt, ...) stay in UTC.
public static class CampusDate
{
    public const string TimeZoneId = "Asia/Hebron";

    private static readonly TimeZoneInfo CampusTimeZone = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);

    // Today's date on campus.
    public static DateOnly Today(TimeProvider clock)
    {
        var campusNow = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), CampusTimeZone);
        return DateOnly.FromDateTime(campusNow.DateTime);
    }
}
