using DingDing.Application.DTOs.Order;
using DingDing.Application.Interfaces;
using DingDing.Domain.Entities;
using DingDing.Domain.Enums;

namespace DingDing.Application.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IGroupBuyRepository _groupBuyRepository;

    public OrderService(IOrderRepository orderRepository, IGroupBuyRepository groupBuyRepository)
    {
        _orderRepository = orderRepository;
        _groupBuyRepository = groupBuyRepository;
    }

    public async Task<(bool Success, string Message, Guid? Id)> CreateAsync(Guid groupBuyId, Guid userId, CreateOrderRequest request)
    {
        var gb = await _groupBuyRepository.GetByIdAsync(groupBuyId);
        if (gb == null) return (false, "團購不存在", null);
        if (gb.Status != GroupBuyStatus.Active) return (false, "團購未開放跟團", null);
        if (gb.EndAt.HasValue && gb.EndAt < DateTime.UtcNow) return (false, "團購已截止", null);

        var existing = await _orderRepository.GetByGroupBuyAndUserAsync(groupBuyId, userId);
        if (existing != null && existing.Status == OrderStatus.Active)
            return (false, "您已跟團，請修改現有訂單", null);

        var currentQty = await _orderRepository.GetActiveQtyByGroupBuyAsync(groupBuyId);
        if (currentQty + request.Qty > gb.MaxQty)
            return (false, $"數量超出上限，剩餘可跟數量：{gb.MaxQty - currentQty}", null);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            GroupBuyId = groupBuyId,
            UserId = userId,
            Qty = request.Qty,
            PriceSnapshot = gb.Price,
            ProductSnapshot = gb.ProductName,
            Note = request.Note,
            Status = OrderStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var id = await _orderRepository.CreateAsync(order);
        return (true, "跟團成功", id);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(Guid orderId, Guid userId, UpdateOrderRequest request)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null) return (false, "訂單不存在");
        if (order.UserId != userId) return (false, "無權限修改");
        if (order.Status == OrderStatus.Cancelled) return (false, "訂單已取消");

        var gb = await _groupBuyRepository.GetByIdAsync(order.GroupBuyId);
        if (gb == null || gb.Status != GroupBuyStatus.Active) return (false, "團購已關閉，無法修改");

        if (request.Qty.HasValue)
        {
            var currentQty = await _orderRepository.GetActiveQtyByGroupBuyAsync(order.GroupBuyId);
            var newTotal = currentQty - order.Qty + request.Qty.Value;
            if (newTotal > gb.MaxQty)
                return (false, $"數量超出上限，剩餘可跟數量：{gb.MaxQty - (currentQty - order.Qty)}");
            order.Qty = request.Qty.Value;
        }

        if (request.Note != null) order.Note = request.Note;

        await _orderRepository.UpdateAsync(order);
        return (true, "更新成功");
    }

    public async Task<(bool Success, string Message)> CancelAsync(Guid orderId, Guid userId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null) return (false, "訂單不存在");
        if (order.UserId != userId) return (false, "無權限取消");
        if (order.Status == OrderStatus.Cancelled) return (false, "訂單已取消");

        await _orderRepository.CancelAsync(orderId);
        return (true, "已取消跟團");
    }

    public async Task<IEnumerable<OrderDto>> GetByGroupBuyAsync(Guid groupBuyId)
    {
        var orders = await _orderRepository.GetByGroupBuyAsync(groupBuyId);
        return orders.Select(ToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetByUserAsync(Guid userId)
    {
        var orders = await _orderRepository.GetByUserAsync(userId);
        return orders.Select(ToDto);
    }

    private static OrderDto ToDto(Order o) => new()
    {
        Id = o.Id,
        GroupBuyId = o.GroupBuyId,
        GroupBuyTitle = o.GroupBuyTitle,
        UserId = o.UserId,
        UserName = o.UserName,
        Qty = o.Qty,
        PriceSnapshot = o.PriceSnapshot,
        ProductSnapshot = o.ProductSnapshot,
        Note = o.Note,
        Status = o.Status.ToString(),
        CreatedAt = o.CreatedAt
    };
}
