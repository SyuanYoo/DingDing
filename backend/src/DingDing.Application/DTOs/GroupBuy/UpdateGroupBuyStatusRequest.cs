using System.ComponentModel.DataAnnotations;

namespace DingDing.Application.DTOs.GroupBuy;

public class UpdateGroupBuyStatusRequest
{
    [Required]
    [Range(0, 4)]
    public short Status { get; set; }
}
