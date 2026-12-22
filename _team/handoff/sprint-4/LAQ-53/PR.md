## LAQ-53: Edit Found Item form

Adds PG-11 `/FoundItems/Edit/{id}` (Security Officer only), reusing the Found Item form: loads with EP-14 and saves with EP-15. A Reserved or Returned item shows the ITEM_NOT_AVAILABLE message and cannot be edited.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/FoundItemsController.cs` | Modified | Adds the Edit(id) action (OfficerOnly). |
| `src/Laqeetha.Web/Views/FoundItems/Edit.cshtml` | Added | PG-11 edit page shell: the shared form with data-item-id. |
| `src/Laqeetha.Web/wwwroot/js/found-item-form.js` | Modified | Edit mode: loads EP-14, saves with EP-15; an item that is not Available shows the ITEM_NOT_AVAILABLE message with the form disabled. |
| `tests/Laqeetha.Tests/Integration/FoundItemFormPageTests.cs` | Modified | Edit page tests and the Description instruction on the edit form. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 290 tests (integration tests on the docker compose SQL Server).
