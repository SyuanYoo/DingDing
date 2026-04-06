using DingDing.Domain.Entities;

namespace DingDing.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    Guid? GetUserIdFromToken(string token);
}
