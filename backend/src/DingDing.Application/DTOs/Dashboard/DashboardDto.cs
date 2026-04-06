using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.DTOs.Order;

namespace DingDing.Application.DTOs.Dashboard;

public class DashboardDto
{
    public IEnumerable<GroupBuyDto> AvailableToday { get; set; } = Enumerable.Empty<GroupBuyDto>();
    public IEnumerable<GroupBuyDto> ClosingSoon { get; set; } = Enumerable.Empty<GroupBuyDto>();
    public IEnumerable<GroupBuyDto> MyGroupBuys { get; set; } = Enumerable.Empty<GroupBuyDto>();
    public IEnumerable<OrderDto> MyOrders { get; set; } = Enumerable.Empty<OrderDto>();
}
