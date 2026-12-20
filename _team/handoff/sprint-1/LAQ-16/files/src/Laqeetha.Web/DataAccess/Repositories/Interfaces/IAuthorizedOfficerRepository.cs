using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

public interface IAuthorizedOfficerRepository
{
    Task<AuthorizedOfficer?> GetByIdAsync(int authorizedOfficerId);

    Task<AuthorizedOfficer?> GetByEmployeeNumberAsync(string employeeNumber);
}
