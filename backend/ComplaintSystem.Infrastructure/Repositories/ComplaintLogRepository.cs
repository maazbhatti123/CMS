using ComplaintSystem.Domain.Entities;
using ComplaintSystem.Infrastructure.Data;
using ComplaintSystem.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComplaintSystem.Infrastructure.Repositories;

// Saves and reads complaint log rows. Rows are only ever added, never edited or deleted.
public class ComplaintLogRepository : IComplaintLogRepository
{
    private readonly AppDbContext _dbContext;

    public ComplaintLogRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(ComplaintLog log)
    {
        _dbContext.ComplaintLogs.Add(log);
        await _dbContext.SaveChangesAsync();
    }

    // Oldest first, so the history reads like a diary.
    public async Task<IReadOnlyList<ComplaintLog>> GetByComplaintIdAsync(int complaintId)
    {
        return await _dbContext.ComplaintLogs
            .AsNoTracking()
            .Where(l => l.ComplaintId == complaintId)
            .OrderBy(l => l.ActionDate)
            .ThenBy(l => l.Id)
            .ToListAsync();
    }
}
