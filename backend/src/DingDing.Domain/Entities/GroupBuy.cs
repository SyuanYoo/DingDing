using DingDing.Domain.Enums;

namespace DingDing.Domain.Entities;

public class GroupBuy
{
    public Guid Id { get; set; }
    public Guid CreatorId { get; set; }
    public string? Title { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int MaxQty { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public GroupBuyStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation (for queries)
    public string? CreatorName { get; set; }
    public int CurrentQty { get; set; }
}
