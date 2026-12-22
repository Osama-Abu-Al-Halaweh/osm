## LAQ-42: Register Found Item API

Adds EP-12 `POST /api/found-items` (Security Officer only): an Officer registers a Found Item with Item Name, Description, Location and Date Found; it is saved with status `Available`. Student-facing responses only ever contain the four fields and the status (BR-08).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/FoundItemRequest.cs` | Added | Request body of EP-12 (and EP-15 later): itemName, description, location, dateFound. Nullable fields, checked by the service. |
| `src/Laqeetha.Web/Business/DTOs/FoundItemResponse.cs` | Added | The FoundItem shape. createdAt is left out of the JSON when it is null, so the Student view has only id, the four fields and status. |
| `src/Laqeetha.Web/Business/Services/FoundItemService.cs` | Added | Register rules: mandatory fields, text limits, Date Found not in the future (campus date). Saves the item as Available. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IFoundItemService.cs` | Added | Interface of the Found Item service (CreateAsync), registered in DI. |
| `src/Laqeetha.Web/Controllers/Api/FoundItemsController.cs` | Added | EP-12 POST /api/found-items: OfficerOnly, returns 201 with a Location header. No business rules here. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers IFoundItemService -> FoundItemService in dependency injection. |
| `tests/Laqeetha.Tests/Integration/RegisterFoundItemTests.cs` | Added | 201 saved as Available with Location; 400 for each empty field, a future date and a too-long name; Student 403; anonymous 401; no anti-forgery 400. |
| `tests/Laqeetha.Tests/Integration/TestFoundItems.cs` | Added | Test helper: creates, finds and counts Found Items directly in the test database. |
| `tests/Laqeetha.Tests/Unit/FoundItemServiceCreateTests.cs` | Added | Unit tests with mocked repositories: Available, trimmed, saved once; one error per field; campus date; the Student view JSON has exactly six fields. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 207 tests (integration tests on the docker compose SQL Server).
