using Identity.API.Dtos;
using Identity.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Identity.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        if (result.Error is not null)
            return Conflict(new { error = result.Error });

        return Ok(result.Response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        if (result.Error is not null)
            return Unauthorized(new { error = result.Error });

        return Ok(result.Response);
    }
}