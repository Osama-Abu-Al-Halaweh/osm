namespace Laqeetha.Web.Business.DTOs;

// Request body of EP-17 POST /api/claims: { "foundItemId": 5, "proofDetails": "..." }.
// There is no user id: the claimant is always the caller from the cookie.
// The fields are nullable so the service can check them and answer 400 with a message next to the field.
public class ClaimRequest
{
    public int? FoundItemId { get; set; }

    public string? ProofDetails { get; set; }
}
