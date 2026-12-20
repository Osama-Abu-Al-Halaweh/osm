using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

public interface IHandoverRepository
{
    Task<Handover?> GetByIdAsync(int handoverId);

    Task<Handover?> GetByClaimIdAsync(int claimId);

    void Add(Handover handover);
}
