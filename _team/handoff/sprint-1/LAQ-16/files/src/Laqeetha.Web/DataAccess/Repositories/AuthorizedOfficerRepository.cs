using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Repositories;

public class AuthorizedOfficerRepository : IAuthorizedOfficerRepository
{
    private readonly LaqeethaDbContext _db;

    public AuthorizedOfficerRepository(LaqeethaDbContext db)
    {
        _db = db;
    }

    public Task<AuthorizedOfficer?> GetByIdAsync(int authorizedOfficerId)
    {
        return _db.AuthorizedOfficers.FirstOrDefaultAsync(a => a.AuthorizedOfficerId == authorizedOfficerId);
    }

    public Task<AuthorizedOfficer?> GetByEmployeeNumberAsync(string employeeNumber)
    {
        return _db.AuthorizedOfficers.FirstOrDefaultAsync(a => a.EmployeeNumber == employeeNumber);
    }
}
