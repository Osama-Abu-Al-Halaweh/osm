using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Handover rules. The Officer always comes from ICurrentUser (the cookie).
public interface IHandoverService
{
    // FR-22: records the handover of a Reserved item for its Approved claim, after "Confirm Recipient Identity".
    // The Handover row and the item becoming Returned are saved together, in one transaction.
    Task<HandoverResponse> RecordAsync(HandoverRequest request);
}
