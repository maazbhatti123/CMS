using ComplaintSystem.Domain.Entities;
using ComplaintSystem.Infrastructure.Data;
using ComplaintSystem.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComplaintSystem.Infrastructure.Repositories;

// Handles all SQL Server queries and updates for Complaint records.
public class ComplaintRepository : IComplaintRepository
{
    private readonly AppDbContext _dbContext;

    public ComplaintRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Complaint?> GetByIdWithUsersAsync(int id)
    {
        return await _dbContext.Complaints
            .Include(c => c.SubmittedByUser)
            .Include(c => c.StatusUpdatedByUser)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IReadOnlyList<Complaint>> GetByUserIdAsync(int userId)
    {
        return await _dbContext.Complaints
            .AsNoTracking()
            .Include(c => c.SubmittedByUser)
            .Include(c => c.StatusUpdatedByUser)
            .Where(c => c.SubmittedByUserId == userId)
            .OrderByDescending(c => c.SubmissionDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Complaint>> GetAllAsync()
    {
        return await _dbContext.Complaints
            .AsNoTracking()
            .Include(c => c.SubmittedByUser)
            .Include(c => c.StatusUpdatedByUser)
            .OrderByDescending(c => c.SubmissionDate)
            .ToListAsync();
    }

    public async Task<string?> GetLatestComplaintNumberByPrefixAsync(string prefix)
    {
        return await _dbContext.Complaints
            .AsNoTracking()
            .Where(c => c.ComplaintNumber.StartsWith(prefix))
            .OrderByDescending(c => c.ComplaintNumber)
            .Select(c => c.ComplaintNumber)
            .FirstOrDefaultAsync();
    }

    public async Task<Complaint> AddAsync(Complaint complaint, ComplaintLog log)
    {
        _dbContext.Complaints.Add(complaint);

        // Linking by object lets EF fill in the new complaint's ID automatically.
        log.Complaint = complaint;
        _dbContext.ComplaintLogs.Add(log);

        // One save = the complaint and its "Submitted" log row are stored together (all or nothing).
        await _dbContext.SaveChangesAsync();

        await _dbContext.Entry(complaint).Reference(c => c.SubmittedByUser).LoadAsync();
        return complaint;
    }

    public async Task UpdateAsync(Complaint complaint, ComplaintLog log)
    {
        _dbContext.Complaints.Update(complaint);
        _dbContext.ComplaintLogs.Add(log);

        // One save = the new status and its "Status Change" log row are stored together (all or nothing).
        await _dbContext.SaveChangesAsync();

        await _dbContext.Entry(complaint).Reference(c => c.StatusUpdatedByUser).LoadAsync();
    }
}
