## LAQ-52: Register Found Item form

Adds PG-11 `/FoundItems/Create` (Security Officer only) with the shared Found Item form (also used by the edit page in US-13). The Description field instructs: enter a general description without distinguishing features.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/FoundItemsController.cs` | Modified | Adds the Create action (OfficerOnly). |
| `src/Laqeetha.Web/Views/FoundItems/Create.cshtml` | Added | PG-11 register page shell using the shared form partial. |
| `src/Laqeetha.Web/Views/FoundItems/Manage.cshtml` | Modified | Adds the Register Found Item link to the placeholder. |
| `src/Laqeetha.Web/Views/FoundItems/_FoundItemForm.cshtml` | Added | Shared Found Item fields (register and edit) with the Description instruction: a general description without distinguishing features. |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Help text (.field-hint) style. |
| `src/Laqeetha.Web/wwwroot/js/found-item-form.js` | Added | Sends the form to EP-12; errors next to the fields; success message. |
| `tests/Laqeetha.Tests/Integration/FoundItemFormPageTests.cs` | Added | Role requirement, form fields, the Description instruction and the Manage link. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 282 tests (integration tests on the docker compose SQL Server).
