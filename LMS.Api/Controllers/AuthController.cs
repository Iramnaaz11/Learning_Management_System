using LMS.Application.DTOs.Auth;
using LMS.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        return Ok(await _authService.RegisterAsync(request));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        return Ok(await _authService.LoginAsync(request));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(string refreshToken)
    {
        return Ok(await _authService.RefreshTokenAsync(refreshToken));
    }

    [HttpPost("register-admin")]
    public async Task<IActionResult> RegisterAdmin(RegisterRequest request)
    {
        request.Role = "Admin";
        return Ok(await _authService.RegisterAsync(request));
    }

}
