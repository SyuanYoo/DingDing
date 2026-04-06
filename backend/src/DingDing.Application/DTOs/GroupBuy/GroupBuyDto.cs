namespace DingDing.Application.DTOs.GroupBuy;

public class GroupBuyDto
{
    public Guid Id { get; set; }
    public Guid CreatorId { get; set; }
    public string? CreatorName { get; set; }
    public string? Title { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int MaxQty { get; set; }
    public int CurrentQty { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
