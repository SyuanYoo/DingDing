namespace DingDing.Application.DTOs.User;

public class UserProfileDto
{
    public Guid Id { get; set; }
    public string Account { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
