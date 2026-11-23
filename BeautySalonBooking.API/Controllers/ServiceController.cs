using BeautySalonBooking.Application.Service.Interfaces;
using BeautySalonBooking.Contracts.Service.Dtos;
using BeautySalonBooking.Contracts.Service.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalonBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public sealed class ServiceController : ControllerBase
{
    private readonly IServiceService _service;
    public ServiceController(IServiceService service) => _service = service;

    [HttpGet("by-category")]
    public async Task<IActionResult> GetByCategory(
        [FromQuery] GetServicesByCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByCategoryAsync(
            request,
            cancellationToken);

        return Ok(result);
    }



    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _service.GetAllAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateServiceRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(request, ct);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}