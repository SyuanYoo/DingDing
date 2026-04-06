using DingDing.Application.Common;
using DingDing.Application.DTOs.Auth;
using DingDing.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DingDing.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse>> Register([FromBody] RegisterRequest request)
    {
        var (success, message) = await _authService.RegisterAsync(request);
        if (!success) return BadRequest(ApiResponse.Fail(message));
        return Ok(ApiResponse.Ok(message));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        var (success, message, data) = await _authService.LoginAsync(request);
        if (!success) return Unauthorized(ApiResponse<LoginResponse>.Fail(message));
        return Ok(ApiResponse<LoginResponse>.Ok(data!, message));
    }

    [HttpPost("logout")]
    public ActionResult<ApiResponse> Logout()
    {
        // JWT is stateless; client discards token
        return Ok(ApiResponse.Ok("已登出"));
    }
}
