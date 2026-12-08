using ComplaintSystem.Domain.Entities;

namespace ComplaintSystem.Infrastructure.Security;

// Keeps password hashing behind an interface so services stay clean and easy to test.
public interface IPasswordHasherService
{
    string HashPassword(User user, string plainPassword);
    bool VerifyPassword(User user, string hashedPassword, string providedPassword);
}
