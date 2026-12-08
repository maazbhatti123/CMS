using ComplaintSystem.Application.DTOs.Auth;

namespace ComplaintSystem.Application.Services.Interfaces;

// Defines authentication operations used by AuthController.
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<UserDto> GetCurrentUserAsync(int userId);
}
