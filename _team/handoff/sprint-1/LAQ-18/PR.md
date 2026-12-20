## LAQ-18: Test infrastructure

Adds the test project with the integration test harness (separate test database, data reset, helpers, controllable clock) and two sample tests.

### Files

| File | Change | What it does |
|---|---|---|
| `Laqeetha.slnx` | Modified | Adds the test project to the solution. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers TimeProvider.System so tests can replace the clock. |
| `tests/Laqeetha.Tests/Integration/AntiforgeryHelper.cs` | Added | Reads the anti-forgery token from a page and adds the RequestVerificationToken header. |
| `tests/Laqeetha.Tests/Integration/AuthenticationHelper.cs` | Added | Creates a test client that logs in through POST /api/auth/login and keeps the cookie. |
| `tests/Laqeetha.Tests/Integration/HomePageTests.cs` | Added | Sample integration test: GET / returns 200. |
| `tests/Laqeetha.Tests/Integration/IntegrationTestBase.cs` | Added | Base class: resets the test data before each integration test. |
| `tests/Laqeetha.Tests/Integration/IntegrationTestCollection.cs` | Added | Puts all integration tests in one collection so they share the database and run one after another. |
| `tests/Laqeetha.Tests/Integration/LaqeethaWebApplicationFactory.cs` | Added | Starts the app in memory against the test database, migrates it once, and resets data in foreign-key order. |
| `tests/Laqeetha.Tests/Integration/TestTimeProvider.cs` | Added | A clock that tests can move forward. |
| `tests/Laqeetha.Tests/Laqeetha.Tests.csproj` | Added | Test project: xUnit, Moq, Mvc.Testing, EF Core SQL Server, reference to the web project. |
| `tests/Laqeetha.Tests/Unit/FoundItemRepositoryMockTests.cs` | Added | Sample unit test with a mocked IFoundItemRepository. |
| `tests/Laqeetha.Tests/Integration/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |
| `tests/Laqeetha.Tests/Unit/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` and `dotnet test` pass (3 tests, test database on the docker compose SQL Server).
