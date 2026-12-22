using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers.Api;

// Found Item endpoints. Thin controller: the rules are in FoundItemService.
// Anti-forgery is checked for every POST, PUT and DELETE by the global filter (Program.cs).
[ApiController]
[Route("api/found-items")]
public class FoundItemsController : ControllerBase
{
    private readonly IFoundItemService _foundItemService;

    public FoundItemsController(IFoundItemService foundItemService)
    {
        _foundItemService = foundItemService;
    }

    // EP-12: POST /api/found-items -> 201 + Location, status "Available". Officers only: a Student gets 403.
    [HttpPost]
    [Authorize(Policy = Policies.OfficerOnly)]
    public async Task<IActionResult> Create(FoundItemRequest request)
    {
        var item = await _foundItemService.CreateAsync(request);
        return Created($"/api/found-items/{item.Id}", item);
    }

    // EP-13: GET /api/found-items?keyword=&location=&dateFrom=&dateTo= -> 200 { items }, newest Date Found first.
    // Students get Available items only (Student view); Officers get every status (Officer view).
    [HttpGet]
    [Authorize(Policy = Policies.Authenticated)]
    public async Task<IActionResult> Search([FromQuery] FoundItemSearchRequest request)
    {
        return Ok(await _foundItemService.SearchAsync(request));
    }

    // EP-14: GET /api/found-items/{id} -> 200. Missing, or not Available for a Student -> 404 (checked in the service).
    [HttpGet("{id:int}")]
    [Authorize(Policy = Policies.Authenticated)]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _foundItemService.GetByIdAsync(id));
    }

    // EP-15: PUT /api/found-items/{id} -> 200 with the updated item. Officers only.
    // 404 missing, 400 invalid, 409 ITEM_NOT_AVAILABLE when Reserved or Returned (checked in the service).
    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.OfficerOnly)]
    public async Task<IActionResult> Update(int id, FoundItemRequest request)
    {
        return Ok(await _foundItemService.UpdateAsync(id, request));
    }

    // EP-16: DELETE /api/found-items/{id} -> 204 No Content. Officers only.
    // Only an Available item with no claims; otherwise 409 ITEM_NOT_AVAILABLE or ITEM_HAS_CLAIMS (checked in the service).
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.OfficerOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        await _foundItemService.DeleteAsync(id);
        return NoContent();
    }
}
