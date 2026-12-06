using BeautySalonBooking.Application.Request.Interfaces;
using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using BeautySalonBooking.Contracts.Request.Requests;
using BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalonBooking.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;
    public RequestsController(IRequestService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var data = await _service.GetAllAsync(ct);
        return Ok(ApiResponse_New<List<RequestListDto>>.SuccessResponse(data, "لیست درخواست‌ها دریافت شد."));
    }

    //[HttpPost("full")]
    //public async Task<IActionResult> CreateFullRequest([FromBody] CreateFullRequest dto, CancellationToken ct)
    //{
    //    try
    //    {
    //        var id = await _service.CreateFullRequestAsync(dto, ct);
    //        return Ok(ApiResponse_New<long>.CreatedResponse(id, "درخواست با موفقیت ثبت شد."));
    //    }
    //    catch (UnauthorizedAccessException ex)
    //    {
    //        return Unauthorized(ApiResponse_New<long>.FailureResponse(ex.Message, 401));
    //    }
    //    catch (Exception ex)
    //    {
    //        var deepestError = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
    //        return BadRequest(ApiResponse_New<long>.FailureResponse(deepestError));
    //    }
    //}

    [HttpPut("change-status")]
    public async Task<IActionResult> ChangeStatus([FromBody] ChangeRequestStatusDto dto, CancellationToken ct)
    {
        try
        {
            await _service.ChangeStatusAsync(dto, ct);
            return Ok(ApiResponse.SuccessResponse("وضعیت درخواست با موفقیت تغییر کرد."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse.FailureResponse(ex.Message, 401));
        }
        catch (Exception ex)
        {
            var deepestError = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
            return BadRequest(ApiResponse.FailureResponse(deepestError));
        }
    }

    [HttpPost("organization-upgrade")]
    public async Task<IActionResult> CreateOrganizationUpgrade(
    [FromBody] CreateOrganizationUpgradeRequest dto, CancellationToken ct)
    {
        try
        {
            var result = await _service.CreateOrganizationUpgradeRequestAsync(dto, ct);

            return Ok(ApiResponse_New<RequestSubmissionResponseDto>
                .CreatedResponse(result, "درخواست ارتقا به سالن ثبت شد."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(
                ApiResponse_New<RequestSubmissionResponseDto>
                    .FailureResponse(ex.Message, 401));
        }
        catch (Exception ex)
        {
            return BadRequest(
                ApiResponse_New<RequestSubmissionResponseDto>
                    .FailureResponse(ex.Message));
        }
    }

    [HttpPost("organization-upgrade/approve")]
    public async Task<IActionResult> ApproveOrganizationUpgrade(
        [FromBody] ApproveOrganizationUpgradeRequest dto, CancellationToken ct)
    {
        try
        {
            await _service.ApproveOrganizationUpgradeRequestAsync(dto, ct);
            return Ok(ApiResponse.SuccessResponse("درخواست تایید و سازمان و شعبه ایجاد شد."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse.FailureResponse(ex.Message, 401));
        }
        catch (Exception ex)
        {
            var deepest = ex.InnerException?.InnerException?.Message
                          ?? ex.InnerException?.Message
                          ?? ex.Message;
            return BadRequest(ApiResponse.FailureResponse(deepest));
        }
    }

    [HttpPost("ApproveServiceProviderRequestAsync")]
    public async Task<IActionResult> ApproveServiceProviderRequestAsync(
      [FromBody] ApproveOrganizationUpgradeRequest dto, CancellationToken ct)
    {
        try
        {
            await _service.ApproveServiceProviderRequestAsync(dto, ct);
            return Ok(ApiResponse.SuccessResponse("درخواست تایید و سازمان و شعبه ایجاد شد."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse.FailureResponse(ex.Message, 401));
        }
        catch (Exception ex)
        {
            var deepest = ex.InnerException?.InnerException?.Message
                          ?? ex.InnerException?.Message
                          ?? ex.Message;
            return BadRequest(ApiResponse.FailureResponse(deepest));
        }
    }

    [HttpGet("organization-upgrade/status")]
    public async Task<IActionResult> GetOrganizationUpgradeStatus(
    CancellationToken ct)
    {
        try
        {
            var result =
                await _service.GetOrganizationUpgradeStatusAsync(ct);

            return Ok(
                ApiResponse_New<OrganizationUpgradeStatusDto>
                    .SuccessResponse(
                        result,
                        "وضعیت ارتقای حساب دریافت شد."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(
                ApiResponse_New<OrganizationUpgradeStatusDto>
                    .FailureResponse(ex.Message, 401));
        }
        catch (Exception ex)
        {
            return BadRequest(
                ApiResponse_New<OrganizationUpgradeStatusDto>
                    .FailureResponse(ex.Message));
        }
    }

    [HttpPost("service-provider-upgrade")]
    public async Task<IActionResult> CreateServiceProviderUpgrade(
    [FromBody] CreateServiceProviderUpgradeRequest dto,
    CancellationToken ct)
    {
        try
        {
            var result = await _service.CreateServiceProviderUpgradeRequestAsync(dto, ct);

            return Ok(
                ApiResponse_New<RequestSubmissionResponseDto>
                    .CreatedResponse(result, "درخواست ارتقای تخصصی با موفقیت ثبت شد."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(
                ApiResponse_New<RequestSubmissionResponseDto>
                    .FailureResponse(ex.Message, 401));
        }
        catch (Exception ex)
        {
            var deepestError = ex.InnerException?.InnerException?.Message
                               ?? ex.InnerException?.Message
                               ?? ex.Message;

            return BadRequest(
                ApiResponse_New<RequestSubmissionResponseDto>
                    .FailureResponse(deepestError));
        }
    }

    [HttpGet("service-provider-upgrade/status")]
    public async Task<IActionResult> GetServiceProviderUpgradeStatus(
    CancellationToken ct)
    {
        try
        {
            var result =
                await _service.GetServiceProviderUpgradeStatusAsync(ct);

            return Ok(
                ApiResponse_New<ServiceProviderUpgradeStatusDto>
                    .SuccessResponse(
                        result,
                        "وضعیت ارتقای تخصصی دریافت شد."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(
                ApiResponse_New<ServiceProviderUpgradeStatusDto>
                    .FailureResponse(ex.Message, 401));
        }
        catch (Exception ex)
        {
            return BadRequest(
                ApiResponse_New<ServiceProviderUpgradeStatusDto>
                    .FailureResponse(ex.Message));
        }
    }

    [HttpGet("by-branch/{branchId}")]
    public async Task<IActionResult> GetByBranchId(long branchId, CancellationToken ct)
    {
        var result = await _service.GetByBranchIdAsync(branchId, ct);
        return Ok(result);
    }
    [HttpPost("approveServiceProviderBranchAsync")]
    public async Task<IActionResult> ApproveServiceProviderBranchAsync([FromBody] ApproveServiceProviderBranchRequestDto dto, CancellationToken ct)
    {
        var result = await _service.ApproveServiceProviderBranchAsync(dto, ct);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}