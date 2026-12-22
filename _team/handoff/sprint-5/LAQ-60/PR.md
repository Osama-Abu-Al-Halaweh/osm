TITLE (copy this line only):
LAQ-60: Student catalog with search and filters

DESCRIPTION (copy everything below this line):
## LAQ-60: Student catalog with search and filters

Replaces the PG-03 /FoundItems placeholder with the Student catalog. It has keyword, location and Date Found range filters (errors appear next to the fields) and a table of the Available items from EP-13. Each item links to PG-04.

### Files

| File | Change | What it does |
|---|---|---|
| src/Laqeetha.Web/Controllers/FoundItemsController.cs | Modified | Updated comment of Index (now the catalog). |
| src/Laqeetha.Web/Views/FoundItems/Index.cshtml | Modified | Catalog page shell: the filters and the table. |
| src/Laqeetha.Web/wwwroot/js/found-items-catalog.js | Added | Calls EP-13 with the filters that have a value. Shows the rows as text, each with a View details link to /FoundItems/Details/{id}. |
| tests/Laqeetha.Tests/Integration/FoundItemsCatalogPageTests.cs | Added | Checks: the Student sees the filters, their error places and the table; the script uses EP-13 and links to the details page; anonymous users are redirected; an Officer gets access denied. |

### How it was checked

- dotnet build passes with 0 warnings and 0 errors.
- dotnet test passes: 369 tests (integration tests on the docker compose SQL Server).
