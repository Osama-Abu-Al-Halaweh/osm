using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// Test helper for the TT-13 item-row lock.
// One session = its own DbContext with its own SQL Server connection and an open transaction,
// like one HTTP request of the application. Two sessions let a test run two transactions at the same time.
public sealed class ItemRowLockSession : IAsyncDisposable
{
    private readonly AsyncServiceScope _scope;

    public LaqeethaDbContext Db { get; }

    public IFoundItemRepository FoundItems { get; }

    public IDbContextTransaction Transaction { get; }

    // The SQL Server session id (@@SPID) of this connection, used to see who is waiting for whom.
    public short SessionId { get; }

    private ItemRowLockSession(AsyncServiceScope scope, LaqeethaDbContext db, IFoundItemRepository foundItems,
        IDbContextTransaction transaction, short sessionId)
    {
        _scope = scope;
        Db = db;
        FoundItems = foundItems;
        Transaction = transaction;
        SessionId = sessionId;
    }

    // Opens the connection, reads its session id, then begins the transaction through the unit of work.
    // lockTimeoutZero: a lock request that would have to wait fails at once with SQL error 1222.
    public static async Task<ItemRowLockSession> StartAsync(LaqeethaWebApplicationFactory factory, bool lockTimeoutZero = false)
    {
        var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        await db.Database.OpenConnectionAsync();

        var sessionId = await db.Database.SqlQuery<short>($"SELECT @@SPID AS [Value]").SingleAsync();
        if (lockTimeoutZero)
        {
            await db.Database.ExecuteSqlAsync($"SET LOCK_TIMEOUT 0");
        }

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var transaction = await unitOfWork.BeginTransactionAsync();
        var foundItems = scope.ServiceProvider.GetRequiredService<IFoundItemRepository>();

        return new ItemRowLockSession(scope, db, foundItems, transaction, sessionId);
    }

    // Waits until SQL Server reports at least one request that is blocked by the given session,
    // and returns the session ids of the blocked requests. It waits for a condition, not for a fixed time:
    // the result does not depend on how fast the machine is (it only gives up after 30 seconds).
    public static async Task<List<short>> WaitForSessionsBlockedByAsync(LaqeethaWebApplicationFactory factory, short blockerSessionId)
    {
        var deadline = DateTime.UtcNow.AddSeconds(30);

        await using var connection = new SqlConnection(factory.ConnectionString);
        await connection.OpenAsync();

        while (true)
        {
            var blocked = new List<short>();
            await using (var command = new SqlCommand(
                "SELECT session_id FROM sys.dm_exec_requests WHERE blocking_session_id = @blocker", connection))
            {
                command.Parameters.AddWithValue("@blocker", blockerSessionId);
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    blocked.Add(reader.GetInt16(0));
                }
            }

            if (blocked.Count > 0)
            {
                return blocked;
            }

            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException($"No request was blocked by session {blockerSessionId}.");
            }

            await Task.Delay(50);
        }
    }

    // Waits until SQL Server reports at least `count` blocked requests in the test database
    // (for example two HTTP requests that both wait for the item-row lock held by a test session).
    // Like WaitForSessionsBlockedByAsync, it waits for a condition, never for a fixed time (it gives up after 30 seconds).
    public static async Task WaitForBlockedRequestsAsync(LaqeethaWebApplicationFactory factory, int count)
    {
        var deadline = DateTime.UtcNow.AddSeconds(30);

        await using var connection = new SqlConnection(factory.ConnectionString);
        await connection.OpenAsync();

        while (true)
        {
            await using (var command = new SqlCommand(
                "SELECT COUNT(*) FROM sys.dm_exec_requests WHERE blocking_session_id <> 0 AND database_id = DB_ID()",
                connection))
            {
                var blocked = (int)(await command.ExecuteScalarAsync())!;
                if (blocked >= count)
                {
                    return;
                }
            }

            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException($"Fewer than {count} requests were blocked.");
            }

            await Task.Delay(50);
        }
    }

    // Disposing the transaction without a commit rolls it back and releases its locks.
    public async ValueTask DisposeAsync()
    {
        await Transaction.DisposeAsync();
        await _scope.DisposeAsync();
    }
}
