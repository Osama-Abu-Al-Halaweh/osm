namespace Laqeetha.Tests.Integration;

// All integration tests share one factory (one test database) and run one after another,
// so a test never sees the data of another test.
[CollectionDefinition(Name)]
public class IntegrationTestCollection : ICollectionFixture<LaqeethaWebApplicationFactory>
{
    public const string Name = "Integration";
}
