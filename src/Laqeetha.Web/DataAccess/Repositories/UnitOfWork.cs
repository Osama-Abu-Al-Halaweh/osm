using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Laqeetha.Web.DataAccess.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly LaqeethaDbContext _db;

    public UnitOfWork(LaqeethaDbContext db)
    {
        _db = db;
    }

    public Task<int> SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }

    public Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return _db.Database.BeginTransactionAsync();
    }
}
