using System.ComponentModel.DataAnnotations;

namespace DingDing.Application.DTOs.GroupBuy;

public class UpdateGroupBuyRequest
{
    [StringLength(200)]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int? MaxQty { get; set; }

    public DateTime? StartAt { get; set; }

    public DateTime? EndAt { get; set; }
}
