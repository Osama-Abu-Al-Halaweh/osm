Title: LAQ-75: Add API documentation as a Postman collection

## LAQ-75: Add API documentation as a Postman collection

Adds the API documentation as a Postman collection (v2.1): EP-01 to EP-26 in folders by area, with purpose, allowed role, headers, body, and
real example responses for success and errors. The Walkthrough folder runs the main scenario for both roles, with one 401 and one 403 check.
It uses the authentication cookie and reads the anti-forgery token from the page before every POST, PUT and DELETE. There are no real
passwords and no live addresses in the files.

### Files

| File | Change | What it does |
|---|---|---|
| `docs/api/Laqeetha.postman_collection.json` | Added | The collection: 26 endpoints with 116 example responses, and the Walkthrough folder. |
| `docs/api/Laqeetha.postman_environment.json` | Added | The environment: baseUrl and employeeNumber. |
| `docs/api/README.md` | Added | How to start the site over https, import, set the variables, run the walkthrough and publish. |
| `docs/api/.gitkeep` | Deleted | Removed: the folder has real files now. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- The code format check passes (`dotnet format --verify-no-changes`).
- `dotnet test` passes: 532 tests (integration tests on the docker compose SQL Server).
- Newman ran the Walkthrough over https with a development certificate: 25 steps, 44 checks, 0 failures.
