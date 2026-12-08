using ComplaintSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ComplaintSystem.Infrastructure.Security;

// Uses ASP.NET Core Identity's PBKDF2 PasswordHasher to securely salt and hash passwords.
public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<User> _hasher = new();

    public string HashPassword(User user, string plainPassword)
    {
        return _hasher.HashPassword(user, plainPassword);
    }

    public bool VerifyPassword(User user, string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
