using ComplaintSystem.Domain.Constants;

namespace ComplaintSystem.Domain.Entities;

// Represents an application account (either a normal User or an Admin).
public class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Stores a one-way salted hash, never the plain-text password.
    public string PasswordHash { get; set; } = string.Empty;

    // Defaults to standard User role so newly registered accounts never get Admin rights accidentally.
    public string Role { get; set; } = Roles.User;

    public DateTime CreatedAt { get; set; }

    // Navigation property for complaints submitted by this user.
    public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
}
