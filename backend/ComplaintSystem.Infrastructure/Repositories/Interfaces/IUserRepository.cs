using ComplaintSystem.Domain.Entities;

namespace ComplaintSystem.Infrastructure.Repositories.Interfaces;

// Abstracts user data access so Application services never depend directly on EF Core.
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<User> AddAsync(User user);
}
