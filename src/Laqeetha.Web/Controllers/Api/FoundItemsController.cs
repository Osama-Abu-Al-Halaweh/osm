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
}
