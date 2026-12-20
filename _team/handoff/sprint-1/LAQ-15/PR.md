## LAQ-15: Initial migration and seed data

Adds the InitialCreate migration, the reference seed data (roles and authorized officers) and the development-only sample found items.

### Files

| File | Change | What it does |
|---|---|---|
| `README.md` | Modified | Getting Started: install dotnet-ef and create the database with dotnet ef database update. |
| `src/Laqeetha.Web/DataAccess/Configurations/AppRoleConfiguration.cs` | Added | Seeds the two roles (Student, SecurityOfficer) with HasData. |
| `src/Laqeetha.Web/DataAccess/Configurations/AuthorizedOfficerConfiguration.cs` | Modified | Seeds the sample authorized Employee Numbers with HasData. |
| `src/Laqeetha.Web/DataAccess/Migrations/20261220144719_InitialCreate.Designer.cs` | Added | Generated metadata of the InitialCreate migration. |
| `src/Laqeetha.Web/DataAccess/Migrations/20261220144719_InitialCreate.cs` | Added | The InitialCreate migration: creates all tables, constraints, indexes and inserts the seed data. |
| `src/Laqeetha.Web/DataAccess/Migrations/LaqeethaDbContextModelSnapshot.cs` | Added | Generated snapshot of the current model, used by EF Core to create the next migration. |
| `src/Laqeetha.Web/DataAccess/Seed/DevelopmentSeeder.cs` | Added | Development-only sample found items in each status, added only when the table is empty. |
| `src/Laqeetha.Web/DataAccess/Seed/ReferenceData.cs` | Added | The fixed reference data: two roles and four sample authorized Employee Numbers. |
| `src/Laqeetha.Web/Program.cs` | Modified | Runs the development seeder at startup in the Development environment. |
| `src/Laqeetha.Web/DataAccess/Seed/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet ef database update` on a clean database creates every CHECK, index and foreign key (all NO ACTION); starting the app twice does not duplicate the seed.
