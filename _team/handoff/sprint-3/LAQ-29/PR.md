## LAQ-29: Shared layout, role-based navigation, Fetch helper

Adds the navigation bar with links by role (anonymous, Student, Security Officer), the shared Fetch helper `api.js` used by every page, and the form/message styles. API data is always inserted as text (NFR-04).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Modified | Navigation bar (PG-16): Login/Register for anonymous users; Found Items, My Lost Reports, My Claims, Notifications (counter placeholder) for Students; Found Items Management, Lost Reports, Claims Review for Officers; a Logout control for logged-in users. Loads api.js on every page. |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Styles for the navigation, cards, form fields, field errors, messages and buttons (no UI framework). |
| `src/Laqeetha.Web/wwwroot/js/api.js` | Added | Shared Fetch helper: JSON, RequestVerificationToken header on POST/PUT/DELETE, `{ ok, status, data, error }` result, loading state, field errors next to the inputs, general message, redirect to /Account/Login on 401 UNAUTHENTICATED, textContent only. |
| `tests/Laqeetha.Tests/Integration/LayoutNavigationTests.cs` | Added | Integration tests: the links for anonymous, Student and Officer, and that every page has the anti-forgery token and api.js. |
| `src/Laqeetha.Web/wwwroot/js/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 86 tests (integration tests on the docker compose SQL Server).
