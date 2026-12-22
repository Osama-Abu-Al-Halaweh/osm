using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// TT-13: the item-row lock (IFoundItemRepository.LockByIdAsync) on the real SQL Server.
// Submit Claim (FR-16) and Approve Claim (FR-19) take this lock first, so two of them on the same item run one after the other.
// The tests are deterministic: they never wait a fixed time; they ask SQL Server who is waiting for whom.
public class ItemRowLockTests : IntegrationTestBase
{
    private const int LockTimeoutError = 1222;

    public ItemRowLockTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Lock_ReturnsTheItem_OrNullWhenItDoesNotExist()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        await using var session = await ItemRowLockSession.StartAsync(Factory);

        var locked = await session.FoundItems.LockByIdAsync(item.FoundItemId);
        var missing = await session.FoundItems.LockByIdAsync(999999);

        Assert.NotNull(locked);
        Assert.Equal("Black Backpack", locked.ItemName);
        Assert.Null(missing);
    }

    // While the first transaction holds the lock, a second lock request on the same item cannot be granted
    // (with LOCK_TIMEOUT 0 it fails at once). After the first transaction rolls back, the lock is free again.
    [Fact]
    public async Task SecondTransaction_CannotLockTheSameItem_UntilTheFirstEnds()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var first = await ItemRowLockSession.StartAsync(Factory);
        await using var second = await ItemRowLockSession.StartAsync(Factory, lockTimeoutZero: true);

        await first.FoundItems.LockByIdAsync(item.FoundItemId);
        var error = await Assert.ThrowsAnyAsync<Exception>(() => second.FoundItems.LockByIdAsync(item.FoundItemId));
        Assert.Equal(LockTimeoutError, FindSqlException(error).Number);

        // Rollback (dispose without commit) releases the lock.
        await first.DisposeAsync();
        var lockedBySecond = await second.FoundItems.LockByIdAsync(item.FoundItemId);
        Assert.NotNull(lockedBySecond);
    }

    // The main proof: the second transaction WAITS (SQL Server shows it blocked by the first one),
    // and continues only after the first commits; it then sees the committed change (Reserved).
    [Fact]
    public async Task SecondTransaction_WaitsUntilTheFirstCommits_ThenSeesItsChange()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        await using var first = await ItemRowLockSession.StartAsync(Factory);
        await using var second = await ItemRowLockSession.StartAsync(Factory);

        var lockedByFirst = await first.FoundItems.LockByIdAsync(item.FoundItemId);
        lockedByFirst!.Status = FoundItemStatus.Reserved;
        await first.Db.SaveChangesAsync();   // saved inside the transaction, not committed yet

        var secondLock = second.FoundItems.LockByIdAsync(item.FoundItemId);

        var blocked = await ItemRowLockSession.WaitForSessionsBlockedByAsync(Factory, first.SessionId);
        Assert.Contains(second.SessionId, blocked);
        Assert.False(secondLock.IsCompleted);

        await first.Transaction.CommitAsync();

        var seenBySecond = await secondLock.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.NotNull(seenBySecond);
        Assert.Equal(FoundItemStatus.Reserved, seenBySecond.Status);
    }

    // The lock is per row: another item can be locked at the same time without waiting.
    [Fact]
    public async Task DifferentItems_DoNotWaitForEachOther()
    {
        var itemA = await TestFoundItems.CreateAsync(Factory, "Black Backpack");
        var itemB = await TestFoundItems.CreateAsync(Factory, "Blue Umbrella");
        await using var first = await ItemRowLockSession.StartAsync(Factory);
        await using var second = await ItemRowLockSession.StartAsync(Factory, lockTimeoutZero: true);

        await first.FoundItems.LockByIdAsync(itemA.FoundItemId);
        var lockedBySecond = await second.FoundItems.LockByIdAsync(itemB.FoundItemId);

        Assert.NotNull(lockedBySecond);
        Assert.Equal("Blue Umbrella", lockedBySecond.ItemName);
    }

    // LockByClaimIdAsync (Approve, Reject, Handover) finds the item through the claim; null for a missing claim.
    [Fact]
    public async Task LockByClaimId_ReturnsTheClaimsItem_OrNullWhenTheClaimDoesNotExist()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await TestUsers.CreateStudentAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id);
        await using var session = await ItemRowLockSession.StartAsync(Factory);

        var locked = await session.FoundItems.LockByClaimIdAsync(claim.ClaimId);
        var missing = await session.FoundItems.LockByClaimIdAsync(999999);

        Assert.NotNull(locked);
        Assert.Equal(item.FoundItemId, locked.FoundItemId);
        Assert.Null(missing);
    }

    // It is the SAME lock as LockByIdAsync (used by Submit): while it is held, the item cannot be locked by id.
    [Fact]
    public async Task LockByClaimId_TakesTheSameItemRowLock_AsLockById()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await TestUsers.CreateStudentAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id);
        await using var first = await ItemRowLockSession.StartAsync(Factory);
        await using var second = await ItemRowLockSession.StartAsync(Factory, lockTimeoutZero: true);

        await first.FoundItems.LockByClaimIdAsync(claim.ClaimId);
        var error = await Assert.ThrowsAnyAsync<Exception>(() => second.FoundItems.LockByIdAsync(item.FoundItemId));

        Assert.Equal(LockTimeoutError, FindSqlException(error).Number);
    }

    // Outside a transaction the lock would end with the SELECT, so the method refuses to run.
    [Fact]
    public async Task Lock_OutsideATransaction_Throws()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        await using var scope = Factory.Services.CreateAsyncScope();
        var foundItems = scope.ServiceProvider.GetRequiredService<IFoundItemRepository>();

        await Assert.ThrowsAsync<InvalidOperationException>(() => foundItems.LockByIdAsync(item.FoundItemId));
    }

    private static SqlException FindSqlException(Exception error)
    {
        for (Exception? current = error; current != null; current = current.InnerException)
        {
            if (current is SqlException sqlException)
            {
                return sqlException;
            }
        }

        throw new InvalidOperationException($"Expected a SqlException, got: {error}");
    }
}
