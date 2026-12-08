using ComplaintSystem.Domain.Entities;

namespace ComplaintSystem.Infrastructure.Repositories.Interfaces;

// Add-only access to the complaint history table (no update or delete methods on purpose).
public interface IComplaintLogRepository
{
    Task AddAsync(ComplaintLog log);
    Task<IReadOnlyList<ComplaintLog>> GetByComplaintIdAsync(int complaintId);
}
