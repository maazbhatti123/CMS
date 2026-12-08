using System.ComponentModel.DataAnnotations;

namespace ComplaintSystem.Application.DTOs.Auth;

// Validates login credentials before they reach the authentication service.
public class LoginRequestDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}
