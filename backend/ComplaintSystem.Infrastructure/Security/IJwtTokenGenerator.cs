using ComplaintSystem.Domain.Entities;

namespace ComplaintSystem.Infrastructure.Security;

// Generates signed JWT bearer tokens for authenticated users.
public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
