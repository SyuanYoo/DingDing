using System.Security.Claims;
using DingDing.Application.Common;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.DTOs.Order;
using DingDing.Application.Interfaces;
using DingDing.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DingDing.API.Controllers;

[ApiController]
[Route("api/history")]
[Authorize]
public class HistoryController : ControllerBase
{
    private readonly GroupBuyService _groupBuyService;
    private readonly OrderService _orderService;

    public HistoryController(GroupBuyService groupBuyService, OrderService orderService)
    {
        _groupBuyService = groupBuyService;
        _orderService = orderService;
    }

    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("groupbuys")]
    public async Task<ActionResult<ApiResponse<PagedResult<GroupBuyDto>>>> GetMyGroupBuys([FromQuery] GroupBuyQueryParams query)
    {
        var result = await _groupBuyService.GetPagedAsync(new GroupBuyQueryParams
        {
            Page = query.Page,
            PageSize = query.PageSize,
            Keyword = query.Keyword
        });
        return Ok(ApiResponse<PagedResult<GroupBuyDto>>.Ok(result));
    }

    [HttpGet("orders")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetMyOrders()
    {
        var orders = await _orderService.GetByUserAsync(CurrentUserId);
        return Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(orders));
    }
}
