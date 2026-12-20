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

    // EP-07: GET /api/lost-reports -> 200 { items } with every report and its owner, newest first. Officers only.
    [HttpGet]
    [Authorize(Policy = Policies.OfficerOnly)]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _lostReportService.GetAllAsync());
    }

    // EP-06: GET /api/lost-reports/my -> 200 { items } with the caller's reports, newest first. Students only.
    [HttpGet("my")]
    [Authorize(Policy = Policies.StudentOnly)]
    public async Task<IActionResult> GetMine()
    {
        return Ok(await _lostReportService.GetMyReportsAsync());
    }

    // EP-08: GET /api/lost-reports/{id} -> 200. Owner Student or any Officer (Officers also get "owner").
    // Another Student -> 403, missing -> 404 (checked in the service).
    [HttpGet("{id:int}")]
    [Authorize(Policy = Policies.Authenticated)]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _lostReportService.GetByIdAsync(id));
    }

    // EP-09: PUT /api/lost-reports/{id} -> 200 with the updated report. Owner Student only (an Officer gets 403).
    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.StudentOnly)]
    public async Task<IActionResult> Update(int id, LostReportRequest request)
    {
        return Ok(await _lostReportService.UpdateAsync(id, request));
    }

    // EP-10: DELETE /api/lost-reports/{id} -> 204 No Content while Open. Owner Student only.
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.StudentOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        await _lostReportService.DeleteAsync(id);
        return NoContent();
    }

    // EP-11: POST /api/lost-reports/{id}/resolve -> 200 with status "Resolved". Owner Student only. No body.
    [HttpPost("{id:int}/resolve")]
    [Authorize(Policy = Policies.StudentOnly)]
    public async Task<IActionResult> Resolve(int id)
    {
        return Ok(await _lostReportService.ResolveAsync(id));
    }
}
