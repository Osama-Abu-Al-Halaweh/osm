using System.Text.Json.Serialization;

namespace Laqeetha.Web.Business.DTOs;

// The Claim shape (Student view): { id, foundItemId, itemName, claimStatus, itemStatus, proofDetails, createdAt }.
// Officer view: the same plus claimant: { firstName, lastName, studentId } and reviewedAt.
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

    // Only set for Officers; when it is null the field is left out of the JSON.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ClaimantResponse? Claimant { get; set; }

    // Officers only: when an Officer approved or rejected the claim (ISO 8601 UTC).
    // Left out of the JSON while it is null (the claim is not reviewed yet, or the caller is a Student).
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? ReviewedAt { get; set; }
}
