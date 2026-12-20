## LAQ-17: Docker Compose local stack

Adds a development Dockerfile and a docker-compose.yml that runs the app and SQL Server together, with settings from a git-ignored .env file.

### Files

| File | Change | What it does |
|---|---|---|
| `.env.example` | Added | Placeholder values for the git-ignored .env file (SA password and connection string). |
| `README.md` | Modified | Getting Started: copy .env.example to .env, docker compose up --build, open http://localhost:8080. |
| `docker-compose.yml` | Added | Two services: web (the app, port 8080) and db (SQL Server 2022 Developer, named volume, healthcheck); web waits for db. |
| `src/Laqeetha.Web/.dockerignore` | Added | Keeps bin/ and obj/ out of the Docker build. |
| `src/Laqeetha.Web/Dockerfile` | Added | Development image: restore, publish, run on port 8080. |
| `src/Laqeetha.Web/Program.cs` | Modified | Applies the migrations at startup in Development before seeding. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `docker compose up --build` starts both containers and http://localhost:8080 loads.
