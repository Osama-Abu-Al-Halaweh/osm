Title: LAQ-79: Verify access matrix, NFR-04 and NFR-06

## LAQ-79: Verify access matrix, NFR-04 and NFR-06

Verification ticket TT-23: tests and documentation only, no application code changed. Every endpoint EP-01 to EP-26 already had its 401/403
tests; a new test checks that the /api routing table is exactly that matrix. NFR-04: `' OR 1=1 --` and `<script>alert(1)</script>` are
stored and returned exactly as sent in every text field, match nothing in the found item search and log nobody in, and no page inserts API
data as HTML. NFR-06: the main operations take 1 to 3 clicks and every validation message is next to its field. One failed check is recorded
with a ticket to raise: registration returns 500 for emails such as `o'brien@ppu.edu`.

### Files

| File | Change | What it does |
|---|---|---|
| `docs/verification/tt-23-results.md` | Added | Results: EP-01..EP-26 matrix with test names, NFR-04 and NFR-06 checks, tickets to raise. |
| `tests/Laqeetha.Tests/Integration/AccessMatrixCompletenessTests.cs` | Added | The /api routing table must be exactly EP-01..EP-26 with their access rules. |
| `tests/Laqeetha.Tests/Integration/PlainTextInputTests.cs` | Added | SQL and script text stored and returned exactly; Student ID, Employee Number and email limits. |
| `tests/Laqeetha.Tests/Integration/SqlInjectionTests.cs` | Added | SQL text in the search and the login: no items, no table or row changes, nobody logged in. |
| `tests/Laqeetha.Tests/Unit/NoRawHtmlInPagesTests.cs` | Added | Fails if a script or view uses innerHTML, outerHTML, insertAdjacentHTML, document.write or Html.Raw. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 519 tests (integration tests on the docker compose SQL Server).
- Browser checks (both roles) and the failed check are recorded in `docs/verification/tt-23-results.md`.
