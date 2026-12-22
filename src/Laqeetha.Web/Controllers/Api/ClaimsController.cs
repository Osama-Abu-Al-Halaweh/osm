using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers.Api;

// Claim endpoints. Thin controller: the rules are in ClaimService.
// Anti-forgery is checked for every POST, PUT and DELETE by the global filter (Program.cs).
[ApiController]
[Route("api/claims")]
public class ClaimsController : ControllerBase
{
    private readonly IClaimService _claimService;

    public ClaimsController(IClaimService claimService)
    {
        _claimService = claimService;
    }

    // EP-17: POST /api/claims { foundItemId, proofDetails } -> 201 + Location, claimStatus "Pending".
    // Students only: an Officer gets 403. 404, 400, 409 ITEM_NOT_AVAILABLE / CLAIM_ALREADY_PENDING are checked in the service.
    [HttpPost]
    [Authorize(Policy = Policies.StudentOnly)]
    public async Task<IActionResult> Submit(ClaimRequest request)
    {
        var claim = await _claimService.SubmitAsync(request);
        return Created($"/api/claims/{claim.Id}", claim);
    }
}
