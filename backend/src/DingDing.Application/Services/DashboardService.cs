using DingDing.Application.DTOs.Dashboard;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.DTOs.Order;
using DingDing.Application.Interfaces;
using DingDing.Domain.Enums;

namespace DingDing.Application.Services;

public class DashboardService
{
    private readonly IGroupBuyRepository _groupBuyRepository;
    private readonly IOrderRepository _orderRepository;

    public DashboardService(IGroupBuyRepository groupBuyRepository, IOrderRepository orderRepository)
    {
        _groupBuyRepository = groupBuyRepository;
        _orderRepository = orderRepository;
    }

    public async Task<DashboardDto> GetDashboardAsync(Guid userId)
    {
        var activeGroupBuys = await _groupBuyRepository.GetActiveAsync();
        var closingSoon = await _groupBuyRepository.GetClosingSoonAsync(24);
        var myGroupBuys = await _groupBuyRepository.GetByCreatorAsync(userId);
        var myOrders = await _orderRepository.GetByUserAsync(userId);

        return new DashboardDto
        {
            AvailableToday = activeGroupBuys.Select(gb => new GroupBuyDto
            {
                Id = gb.Id,
                CreatorId = gb.CreatorId,
                CreatorName = gb.CreatorName,
                Title = gb.Title,
                ProductName = gb.ProductName,
                Price = gb.Price,
                MaxQty = gb.MaxQty,
                CurrentQty = gb.CurrentQty,
                EndAt = gb.EndAt,
                Status = ((GroupBuyStatus)gb.Status).ToString(),
                CreatedAt = gb.CreatedAt
            }),
            ClosingSoon = closingSoon.Select(gb => new GroupBuyDto
            {
                Id = gb.Id,
                CreatorId = gb.CreatorId,
                CreatorName = gb.CreatorName,
                Title = gb.Title,
                ProductName = gb.ProductName,
                Price = gb.Price,
                MaxQty = gb.MaxQty,
                CurrentQty = gb.CurrentQty,
                EndAt = gb.EndAt,
                Status = ((GroupBuyStatus)gb.Status).ToString(),
                CreatedAt = gb.CreatedAt
            }),
            MyGroupBuys = myGroupBuys.Select(gb => new GroupBuyDto
            {
                Id = gb.Id,
                CreatorId = gb.CreatorId,
                Title = gb.Title,
                ProductName = gb.ProductName,
                Price = gb.Price,
                MaxQty = gb.MaxQty,
                CurrentQty = gb.CurrentQty,
                EndAt = gb.EndAt,
                Status = ((GroupBuyStatus)gb.Status).ToString(),
                CreatedAt = gb.CreatedAt
            }),
            MyOrders = myOrders.Select(o => new OrderDto
            {
                Id = o.Id,
                GroupBuyId = o.GroupBuyId,
                GroupBuyTitle = o.GroupBuyTitle,
                UserId = o.UserId,
                Qty = o.Qty,
                PriceSnapshot = o.PriceSnapshot,
                ProductSnapshot = o.ProductSnapshot,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt
            })
        };
    }
}
