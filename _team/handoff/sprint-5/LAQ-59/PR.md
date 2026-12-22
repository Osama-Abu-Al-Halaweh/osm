Title: LAQ-59: Delete Found Item with confirmation

## LAQ-59: Delete Found Item with confirmation

Adds the Delete action with confirmation on PG-10 /FoundItems/Manage, using EP-16. Delete is offered for Available items only (like Edit). A
204 shows a success message and reloads the list (AC-1). A 409 ITEM_HAS_CLAIMS (AC-2) or ITEM_NOT_AVAILABLE (AC-3) shows the API message,
and the item stays.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Views/FoundItems/Manage.cshtml` | Modified | Adds the page message place for the Delete results. |
| `src/Laqeetha.Web/wwwroot/js/found-items-manage.js` | Modified | Delete on Available rows: confirm, DELETE /api/found-items/{id}, show the result as text, reload. |
| `tests/Laqeetha.Tests/Integration/FoundItemsManagePageTests.cs` | Modified | Message place; the script confirms, calls EP-16 and shows Delete only on Available rows. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 365 tests (integration tests on the docker compose SQL Server).
