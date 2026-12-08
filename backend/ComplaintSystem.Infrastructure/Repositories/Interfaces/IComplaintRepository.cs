using ComplaintSystem.Domain.Entities;

namespace ComplaintSystem.Infrastructure.Repositories.Interfaces;

// Abstracts complaint queries and writes so only the repository touches AppDbContext.
public interface IComplaintRepository
{
    Task<Complaint?> GetByIdWithUsersAsync(int id);
    Task<IReadOnlyList<Complaint>> GetByUserIdAsync(int userId);
    Task<IReadOnlyList<Complaint>> GetAllAsync();
    Task<string?> GetLatestComplaintNumberByPrefixAsync(string prefix);
    Task<Complaint> AddAsync(Complaint complaint, ComplaintLog log);
    Task UpdateAsync(Complaint complaint, ComplaintLog log);
}
