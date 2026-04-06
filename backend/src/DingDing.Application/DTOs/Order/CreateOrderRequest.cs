using System.ComponentModel.DataAnnotations;

namespace DingDing.Application.DTOs.Order;

public class CreateOrderRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int Qty { get; set; }

    public string? Note { get; set; }
}
