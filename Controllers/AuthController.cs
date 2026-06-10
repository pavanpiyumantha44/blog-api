using BlogApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = await _authService.RegisterAsync(
            request.Username, 
            request.Email, 
            request.Password
        );
        
        if (user == null)
            return BadRequest(new { message = "Username or email already exists" });
        
        return Ok(new { message = "User registered successfully", userId = user.Id });
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto.Email, dto.Password);
        if (response == null)
            return Unauthorized("Invalid email or password");
        
        return Ok(response);
    }
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        var response = await _authService.RefreshTokenAsync(dto.RefreshToken);
        if (response == null)
            return Unauthorized("Invalid or expired refresh token");
        
        return Ok(response);
    }
}

// Request DTOs
public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
public class RefreshTokenDto
{
    public string RefreshToken { get; set; } = string.Empty;
}