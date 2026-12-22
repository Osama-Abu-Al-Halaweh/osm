namespace Laqeetha.Web.Business.DTOs;

// The Claim shape (Student view): { id, foundItemId, itemName, claimStatus, itemStatus, proofDetails, createdAt }.
// itemStatus is the CURRENT status of the found item (Available, Reserved or Returned).
public class ClaimResponse
{
    public int Id { get; set; }

    public int FoundItemId { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public string ClaimStatus { get; set; } = string.Empty;

    public string ItemStatus { get; set; } = string.Empty;

    public string ProofDetails { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }       // ISO 8601 UTC, for example "2026-12-22T09:30:00Z"
}
