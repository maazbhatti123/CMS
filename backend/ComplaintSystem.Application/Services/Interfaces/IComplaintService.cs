using ComplaintSystem.Application.DTOs.Complaints;

namespace ComplaintSystem.Application.Services.Interfaces;

// Defines all complaint business operations used by ComplaintsController.
public interface IComplaintService
{
    Task<ComplaintDto> CreateComplaintAsync(int userId, CreateComplaintDto request);
    Task<IReadOnlyList<ComplaintDto>> GetMyComplaintsAsync(int userId);
    Task<IReadOnlyList<ComplaintDto>> GetAllComplaintsAsync();
    Task<ComplaintDto> GetComplaintByIdAsync(int complaintId, int requesterUserId, string requesterRole);
    Task<ComplaintDto> UpdateComplaintStatusAsync(int complaintId, int adminUserId, UpdateComplaintStatusDto request);
    Task<TimelineEntryDto> AddCommentAsync(int complaintId, int adminUserId, AddCommentDto request);
    Task<IReadOnlyList<TimelineEntryDto>> GetTimelineAsync(int complaintId, int requesterUserId, string requesterRole);
}
