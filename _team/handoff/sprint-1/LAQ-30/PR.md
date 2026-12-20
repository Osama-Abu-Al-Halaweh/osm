## LAQ-30: Hosting feasibility spike

Adds the hosting feasibility research for the demo and a recommendation.

### Files

| File | Change | What it does |
|---|---|---|
| `docs/decisions/hosting.md` | Added | Hosting options compared (SQL Server support, free limits, HTTPS, sleeping, setup) with sources and a recommendation. |

### How it was checked

- `dotnet build` and `dotnet test` pass (3 tests, test database on the docker compose SQL Server).
