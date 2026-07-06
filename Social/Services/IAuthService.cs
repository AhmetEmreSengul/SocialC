using Social.Dtos;

namespace Social.Services;

public interface IAuthService
{
    Task<object> CheckAuth(string? userId);
    Task<(bool Success, object? Result)> Register(RegisterDto dto);
    Task<(bool Success, object? Result)> Login(LoginDto dto);
}