using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers.Api;

// Handover endpoint (FR-22). Thin controller: the rules are in HandoverService.
// Anti-forgery is checked for every POST by the global filter (Program.cs).
[ApiController]
[Route("api/handovers")]
public class HandoversController : ControllerBase
{
    private readonly IHandoverService _handoverService;

    public HandoversController(IHandoverService handoverService)
    {
        _handoverService = handoverService;
    }

    // EP-26: POST /api/handovers { claimId, identityConfirmed } -> 201 + Location with { id, claimId, officerId, handoverAt }.
    // Officers only: a Student gets 403. 404, 400 HANDOVER_NOT_CONFIRMED, 409 CLAIM_NOT_APPROVED / ITEM_NOT_RESERVED
    // are checked in the service.
    [HttpPost]
    [Authorize(Policy = Policies.OfficerOnly)]
    public async Task<IActionResult> Record(HandoverRequest request)
    {
        var handover = await _handoverService.RecordAsync(request);
        return Created($"/api/handovers/{handover.Id}", handover);
    }
}
