namespace Laqeetha.Tests.Integration;

// Base class for integration tests: gives access to the factory and empties the test data before each test.
[Collection(IntegrationTestCollection.Name)]
public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected LaqeethaWebApplicationFactory Factory { get; }

    protected IntegrationTestBase(LaqeethaWebApplicationFactory factory)
    {
        Factory = factory;
    }

    public Task InitializeAsync()
    {
        return Factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
