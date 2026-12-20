using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.Services;

namespace Laqeetha.Tests.Unit;

// CampusDate: "today" is the date in Palestine (Asia/Hebron), taken from the controllable clock.
public class CampusDateTests
{
    [Fact]
    public void At2330Utc_ItIsAlreadyTheNextDayOnCampus()
    {
        var clock = new TestTimeProvider();
        clock.SetUtcNow(new DateTimeOffset(2026, 12, 21, 23, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 12, 22), CampusDate.Today(clock));
    }

    [Fact]
    public void At2330Utc_InSummerTime_ItIsAlsoTheNextDayOnCampus()
    {
        var clock = new TestTimeProvider();
        clock.SetUtcNow(new DateTimeOffset(2026, 7, 15, 23, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 7, 16), CampusDate.Today(clock));
    }

    [Fact]
    public void AtNoonUtc_ItIsTheSameDay()
    {
        var clock = new TestTimeProvider();
        clock.SetUtcNow(new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 12, 21), CampusDate.Today(clock));
    }
}
