using System.ComponentModel.DataAnnotations;

namespace DingDing.Application.DTOs.User;

public class UpdateProfileRequest
{
    [StringLength(100)]
    public string? Name { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Phone]
    public string? Phone { get; set; }
}
