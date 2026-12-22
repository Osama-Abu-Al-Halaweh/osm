namespace Laqeetha.Web.Business.DTOs;

// Request body of EP-26 POST /api/handovers: { "claimId": 9, "identityConfirmed": true }.
// There is no Student ID and no Officer ID: the recipient is the claim's claimant, and the Officer is the caller
// from the cookie. Any other field in the body is ignored.
// identityConfirmed must be true (API-D5); it is checked but never stored.
// The fields are nullable so the service can check them and answer 400 with a clear message.
public class HandoverRequest
{
    public int? ClaimId { get; set; }

    public bool? IdentityConfirmed { get; set; }
}
