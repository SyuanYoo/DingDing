using DingDing.Domain.Enums;

namespace DingDing.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public Guid GroupBuyId { get; set; }
    public Guid UserId { get; set; }
    public int Qty { get; set; }
    public decimal PriceSnapshot { get; set; }
    public string? ProductSnapshot { get; set; }
    public string? Note { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation (for queries)
    public string? GroupBuyTitle { get; set; }
    public string? UserName { get; set; }
}
