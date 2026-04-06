namespace DingDing.Application.DTOs.Order;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid GroupBuyId { get; set; }
    public string? GroupBuyTitle { get; set; }
    public Guid UserId { get; set; }
    public string? UserName { get; set; }
    public int Qty { get; set; }
    public decimal PriceSnapshot { get; set; }
    public string? ProductSnapshot { get; set; }
    public string? Note { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
