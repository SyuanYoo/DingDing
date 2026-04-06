using System.ComponentModel.DataAnnotations;

namespace DingDing.Application.DTOs.Auth;

public class LoginRequest
{
    [Required]
    public string Account { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
