using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Social.Dtos;
using Social.Models;

namespace Social.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _config;

    public AuthService(
        UserManager<User> userManager,
        IConfiguration config
    )
    {
        _userManager = userManager;
        _config = config;
    }
    public async Task<object?> CheckAuth(string? userId)
    {
        if (userId == null) return null;

        var user = await _userManager.FindByIdAsync(userId);

        if (userId == null) return null;

        return new
        {
            id = user.Id,
            email = user.Email,
            username = user.UserName
        };
    }
    public async Task<(bool Success, object? Result)> Register(RegisterDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);

        if (existing != null)
            return (false, "User already exists");

        var user = new User
        {
            Email = dto.Email,
            UserName = dto.Username
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return (false, result.Errors.Select(e => e.Description));
        }

        return (true, null);
    }

    public async Task<(bool Success, object? Result)> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null)
            return (false, "User not found");

        if (!await _userManager.CheckPasswordAsync(user, dto.Password))
            return (false, "Invalid credentials");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return (true, new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            user = new
            {
                id = user.Id,
                email = user.Email,
                username = user.UserName
            }
        });
    }

}