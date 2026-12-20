using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

public interface IClaimRepository
{
    // Includes the found item and the claimant.
    Task<Claim?> GetByIdAsync(int claimId);

    // Claims on one found item, oldest first.
    Task<List<Claim>> GetByFoundItemAsync(int foundItemId);

    // Claims of one student, newest first.
    Task<List<Claim>> GetByClaimantAsync(int claimantId);

    // All claims (optionally only one status), newest first (officer view).
    Task<List<Claim>> GetAllAsync(string? status);

    void Add(Claim claim);
}
