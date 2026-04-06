using System.Security.Claims;
using DingDing.Application.Common;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DingDing.API.Controllers;

[ApiController]
[Route("api/groupbuys")]
public class GroupBuysController : ControllerBase
{
    private readonly GroupBuyService _groupBuyService;

    public GroupBuysController(GroupBuyService groupBuyService)
    {
        _groupBuyService = groupBuyService;
    }

    private Guid? CurrentUserId
    {
        get
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }

    private bool IsAdmin => User.IsInRole("Admin");

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<GroupBuyDto>>>> GetAll([FromQuery] GroupBuyQueryParams query)
    {
        var result = await _groupBuyService.GetPagedAsync(query);
        return Ok(ApiResponse<PagedResult<GroupBuyDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<GroupBuyDto>>> GetById(Guid id)
    {
        var gb = await _groupBuyService.GetByIdAsync(id);
        if (gb == null) return NotFound(ApiResponse<GroupBuyDto>.Fail("團購不存在"));
        return Ok(ApiResponse<GroupBuyDto>.Ok(gb));
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<Guid>>> Create([FromBody] CreateGroupBuyRequest request)
    {
        var (success, message, id) = await _groupBuyService.CreateAsync(CurrentUserId!.Value, request);
        if (!success) return BadRequest(ApiResponse<Guid>.Fail(message));
        return CreatedAtAction(nameof(GetById), new { id }, ApiResponse<Guid>.Ok(id!.Value, message));
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Update(Guid id, [FromBody] UpdateGroupBuyRequest request)
    {
        var (success, message) = await _groupBuyService.UpdateAsync(id, CurrentUserId!.Value, request);
        if (!success) return BadRequest(ApiResponse.Fail(message));
        return Ok(ApiResponse.Ok(message));
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> UpdateStatus(Guid id, [FromBody] UpdateGroupBuyStatusRequest request)
    {
        var (success, message) = await _groupBuyService.UpdateStatusAsync(id, CurrentUserId!.Value, IsAdmin, request.Status);
        if (!success) return BadRequest(ApiResponse.Fail(message));
        return Ok(ApiResponse.Ok(message));
    }
}
