using System.Security.Claims;
using DingDing.Application.Common;
using DingDing.Application.DTOs.Order;
using DingDing.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DingDing.API.Controllers;

[ApiController]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpPost("api/groupbuys/{groupBuyId:guid}/orders")]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(Guid groupBuyId, [FromBody] CreateOrderRequest request)
    {
        var (success, message, id) = await _orderService.CreateAsync(groupBuyId, CurrentUserId, request);
        if (!success) return BadRequest(ApiResponse<Guid>.Fail(message));
        return Ok(ApiResponse<Guid>.Ok(id!.Value, message));
    }

    [HttpGet("api/groupbuys/{groupBuyId:guid}/orders")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetByGroupBuy(Guid groupBuyId)
    {
        var orders = await _orderService.GetByGroupBuyAsync(groupBuyId);
        return Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(orders));
    }

    [HttpPut("api/orders/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> Update(Guid id, [FromBody] UpdateOrderRequest request)
    {
        var (success, message) = await _orderService.UpdateAsync(id, CurrentUserId, request);
        if (!success) return BadRequest(ApiResponse.Fail(message));
        return Ok(ApiResponse.Ok(message));
    }

    [HttpDelete("api/orders/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> Cancel(Guid id)
    {
        var (success, message) = await _orderService.CancelAsync(id, CurrentUserId);
        if (!success) return BadRequest(ApiResponse.Fail(message));
        return Ok(ApiResponse.Ok(message));
    }
}
