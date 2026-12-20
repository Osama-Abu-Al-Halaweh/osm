using Microsoft.EntityFrameworkCore.Storage;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

// Saves the changes of all repositories together (they share one DbContext per request).
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();

    // For operations that change several tables and must succeed or fail together:
    //   await using var transaction = await unitOfWork.BeginTransactionAsync();
    //   ... changes ... await unitOfWork.SaveChangesAsync(); await transaction.CommitAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}
