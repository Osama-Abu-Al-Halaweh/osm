Title: LAQ-60: Student catalog with search and filters

## LAQ-60: Student catalog with search and filters

Replaces the PG-03 /FoundItems placeholder with the Student catalog. It has keyword, location and Date Found range filters (errors appear
next to the fields) and a table of the Available items from EP-13. Each item links to PG-04.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/FoundItemsController.cs` | Modified | Updated comment of Index (now the catalog). |
| `src/Laqeetha.Web/Views/FoundItems/Index.cshtml` | Modified | Catalog page shell: the filters and the table. |
| `src/Laqeetha.Web/wwwroot/js/found-items-catalog.js` | Added | Calls EP-13 with the filled filters; shows rows as text with a View details link. |
| `tests/Laqeetha.Tests/Integration/FoundItemsCatalogPageTests.cs` | Added | Filters, error places and table; script uses EP-13 and the details link; role checks. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 369 tests (integration tests on the docker compose SQL Server).
