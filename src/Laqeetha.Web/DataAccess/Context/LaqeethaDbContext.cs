using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Context;

// The EF Core database context: Identity tables (users, roles) + the six application tables
// + one technical table with the keys that protect the login cookies.
public class LaqeethaDbContext : IdentityDbContext<User, AppRole, int>, IDataProtectionKeyContext
{
    public LaqeethaDbContext(DbContextOptions<LaqeethaDbContext> options)
        : base(options)
    {
    }

    public DbSet<AuthorizedOfficer> AuthorizedOfficers => Set<AuthorizedOfficer>();
    public DbSet<LostReport> LostReports => Set<LostReport>();
    public DbSet<FoundItem> FoundItems => Set<FoundItem>();
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Handover> Handovers => Set<Handover>();
    public DbSet<Notification> Notifications => Set<Notification>();

    // Written and read by ASP.NET Core only (see AddDataProtection in Program.cs).
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity tables first, then one configuration class per entity (DataAccess/Configurations).
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(LaqeethaDbContext).Assembly);

        // No cascade deletes anywhere, also for the Identity tables (which cascade by default).
        foreach (var foreignKey in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
        }
    }
}
