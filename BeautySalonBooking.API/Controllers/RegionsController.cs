using BeautySalonBooking.Application.Geography.Interfaces;
using BeautySalonBooking.Contracts.Geography.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalonBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RegionsController : ControllerBase
{
    private readonly IRegionService _service;
    public RegionsController(IRegionService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetByParentId([FromQuery] int? parentId, CancellationToken ct)
    {
        var result = await _service.GetByParentIdAsync(parentId, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRegionRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateRegionRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(request, ct);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}