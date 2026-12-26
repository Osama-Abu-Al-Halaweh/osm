using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Laqeetha.Web.DataAccess.Context;

// Used by GET /health: healthy when the database answers. No error details are returned.
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly LaqeethaDbContext _db;

    public DatabaseHealthCheck(LaqeethaDbContext db)
    {
        _db = db;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // CanConnectAsync returns false (no exception) when the database cannot be reached.
        return await _db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy();
    }
}
