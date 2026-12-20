using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers.Api;

// Lost Report endpoints. Thin controller: the rules are in LostReportService.
// Anti-forgery is checked for every POST, PUT and DELETE by the global filter (Program.cs).
[ApiController]
[Route("api/lost-reports")]
public class LostReportsController : ControllerBase
{
    private readonly ILostReportService _lostReportService;

    public LostReportsController(ILostReportService lostReportService)
    {
        _lostReportService = lostReportService;
    }

    // EP-05: POST /api/lost-reports -> 201 + Location. Students only (BR-03): an Officer gets 403.
    [HttpPost]
    [Authorize(Policy = Policies.StudentOnly)]
    public async Task<IActionResult> Create(LostReportRequest request)
    {
        var report = await _lostReportService.CreateAsync(request);
        return Created($"/api/lost-reports/{report.Id}", report);
    }
}
