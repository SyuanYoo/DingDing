using DingDing.Application.Common;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.DTOs.User;
using DingDing.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DingDing.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminController(AdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<PagedResult<UserProfileDto>>>> GetUsers(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _adminService.GetUsersAsync(page, pageSize);
        return Ok(ApiResponse<PagedResult<UserProfileDto>>.Ok(result));
    }

    [HttpPatch("users/{id:guid}/status")]
    public async Task<ActionResult<ApiResponse>> UpdateUserStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        var (success, message) = await _adminService.UpdateUserStatusAsync(id, request.Status);
        if (!success) return BadRequest(ApiResponse.Fail(message));
        return Ok(ApiResponse.Ok(message));
    }

    [HttpGet("groupbuys")]
    public async Task<ActionResult<ApiResponse<PagedResult<GroupBuyDto>>>> GetGroupBuys(
        [FromQuery] GroupBuyQueryParams query)
    {
        var result = await _adminService.GetGroupBuysAsync(query);
        return Ok(ApiResponse<PagedResult<GroupBuyDto>>.Ok(result));
    }

    [HttpPatch("groupbuys/{id:guid}/status")]
    public async Task<ActionResult<ApiResponse>> UpdateGroupBuyStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        var (success, message) = await _adminService.UpdateGroupBuyStatusAsync(id, request.Status);
        if (!success) return BadRequest(ApiResponse.Fail(message));
        return Ok(ApiResponse.Ok(message));
    }
}

public class UpdateStatusRequest
{
    public short Status { get; set; }
}
