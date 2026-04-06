using DingDing.Application.DTOs.Auth;
using DingDing.Application.Interfaces;
using DingDing.Domain.Entities;
using DingDing.Domain.Enums;

namespace DingDing.Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public AuthService(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.AccountExistsAsync(request.Account))
            return (false, "帳號已存在");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Account = request.Account,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Role = UserRole.Member,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.CreateAsync(user);
        return (true, "註冊成功");
    }

    public async Task<(bool Success, string Message, LoginResponse? Data)> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByAccountAsync(request.Account);
        if (user == null)
            return (false, "帳號或密碼錯誤", null);

        if (user.Status == UserStatus.Disabled)
            return (false, "帳號已停用", null);

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return (false, "帳號或密碼錯誤", null);

        var token = _jwtService.GenerateToken(user);
        var response = new LoginResponse
        {
            Token = token,
            Account = user.Account,
            Name = user.Name,
            Role = user.Role.ToString(),
            ExpiresAt = DateTime.UtcNow.AddHours(24)
        };

        return (true, "登入成功", response);
    }
}
