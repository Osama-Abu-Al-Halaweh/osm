namespace Laqeetha.Tests.Integration;

// A clock that tests control. The application gets the time from TimeProvider (registered in Program.cs),
// and the test factory replaces it with this class, so a test can move time forward
// (for example to check the 30-minute idle timeout) without waiting.
public class TestTimeProvider : TimeProvider
{
    private DateTimeOffset _utcNow;

    public TestTimeProvider()
    {
        _utcNow = DateTimeOffset.UtcNow;
    }

    public override DateTimeOffset GetUtcNow()
    {
        return _utcNow;
    }

    public void Advance(TimeSpan duration)
    {
        _utcNow = _utcNow.Add(duration);
    }

    public void SetUtcNow(DateTimeOffset utcNow)
    {
        _utcNow = utcNow;
    }
}
