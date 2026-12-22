namespace Laqeetha.Web.Business.DTOs;

// The Handover shape: { id, claimId, officerId, handoverAt }.
public class HandoverResponse
{
    public int Id { get; set; }

    public int ClaimId { get; set; }

    public int OfficerId { get; set; }          // the Officer who recorded the handover (from the session)

    public DateTime HandoverAt { get; set; }    // ISO 8601 UTC
}
