using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Social.Dtos;
using Social.Services;

namespace Social.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    [Authorize]
    [HttpGet("check-auth")]
    public async Task<IActionResult> CheckAuth()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _authService.CheckAuth(userId);

        if (user == null)
        {
            return Unauthorized();
        }

        return Ok(user);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _authService.Register(dto);

        if (!result.Success)
        {
            return BadRequest(result.Result);
        }

        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _authService.Login(dto);

        if (!result.Success)
        {
            if (((string?)result.Result) == "user not found")
            {
                return NotFound(result.Result);
            }
            return BadRequest(result.Result);
        }

        return Ok(result.Result);
    }
}