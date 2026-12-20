using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

public interface ILostReportRepository
{
    Task<LostReport?> GetByIdAsync(int lostReportId);

    // Reports of one student, newest first.
    Task<List<LostReport>> GetByOwnerAsync(int ownerId);

    // All reports with their owners, newest first (officer view).
    Task<List<LostReport>> GetAllAsync();

    void Add(LostReport lostReport);

    void Remove(LostReport lostReport);
}
