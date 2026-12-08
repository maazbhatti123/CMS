namespace ComplaintSystem.Application.DTOs.Auth;

// Returned after successful login or registration so the client gets both the JWT and user profile.
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = null!;
}
