## LAQ-12: MVC skeleton, DI and EF Core packages

Turns the empty web project into an ASP.NET Core MVC skeleton, adds the EF Core and Identity packages, a .gitignore, and removes the build output that was tracked by mistake.

### Files

| File | Change | What it does |
|---|---|---|
| `.gitignore` | Added | Standard .NET ignore rules: build output (bin/, obj/), IDE files and the .env file are never committed. |
| `src/Laqeetha.Web/Controllers/HomeController.cs` | Added | MVC controller for the home page (Index) and the error page (Error). |
| `src/Laqeetha.Web/Laqeetha.Web.csproj` | Modified | Adds the EF Core SQL Server, EF Core Design and Identity EF Core packages (10.0.16). |
| `src/Laqeetha.Web/Program.cs` | Modified | MVC pipeline: controllers with views, exception handler + HSTS outside Development, HTTPS redirection, static files, routing, authorization, API controllers and the default route. |
| `src/Laqeetha.Web/Views/Home/Index.cshtml` | Added | Placeholder home page. |
| `src/Laqeetha.Web/Views/Shared/Error.cshtml` | Added | Friendly error page shown outside Development. |
| `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Added | Shared layout: header with the Laqeetha name, RenderBody, footer and an optional Scripts section. |
| `src/Laqeetha.Web/Views/_ViewImports.cshtml` | Added | Common using and tag helpers for all views. |
| `src/Laqeetha.Web/Views/_ViewStart.cshtml` | Added | Makes every view use _Layout. |
| `src/Laqeetha.Web/appsettings.Development.json` | Modified | DefaultConnection for a local SQL Server with Windows authentication (no password). |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Added | Simple base styles for the layout. |
| `src/Laqeetha.Web/Views/Shared/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |
| `src/Laqeetha.Web/wwwroot/css/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |
| `src/Laqeetha.Web/bin/** (9 files)` | Deleted | Build output removed from git (it is now ignored by .gitignore). |
| `src/Laqeetha.Web/obj/** (30 files)` | Deleted | Build output removed from git (it is now ignored by .gitignore). |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet run` shows the placeholder home page with the layout and CSS.
