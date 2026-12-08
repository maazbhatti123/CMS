using ComplaintSystem.Application.DTOs.Complaints;
using ComplaintSystem.Application.Exceptions;
using ComplaintSystem.Application.Services.Interfaces;
using ComplaintSystem.Domain.Constants;
using ComplaintSystem.Domain.Entities;
using ComplaintSystem.Domain.Enums;
using ComplaintSystem.Infrastructure.Repositories.Interfaces;

namespace ComplaintSystem.Application.Services;

// Holds all business rules for complaints: submission, ownership checks, status steps, comments and history.
public class ComplaintService : IComplaintService
{
    private readonly IComplaintRepository _complaintRepository;
    private readonly IComplaintLogRepository _logRepository;
    private readonly IUserRepository _userRepository;

    public ComplaintService(
        IComplaintRepository complaintRepository,
        IComplaintLogRepository logRepository,
        IUserRepository userRepository)
    {
        _complaintRepository = complaintRepository;
        _logRepository = logRepository;
        _userRepository = userRepository;
    }

    public async Task<ComplaintDto> CreateComplaintAsync(int userId, CreateComplaintDto request)
    {
        var subject = request.Subject.Trim();
        var description = request.Description.Trim();

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new BadRequestException("Subject is required.");
        }

        if (subject.Length > 150)
        {
            throw new BadRequestException("Subject cannot exceed 150 characters.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new BadRequestException("Description is required.");
        }

        if (description.Length > 2000)
        {
            throw new BadRequestException("Description cannot exceed 2000 characters.");
        }

        var user = await GetUserOrThrowAsync(userId);

        var now = DateTime.UtcNow;
        var complaintNumber = await GenerateNextComplaintNumberAsync(now.Year);

        var complaint = new Complaint
        {
            ComplaintNumber = complaintNumber,
            Subject = subject,
            Description = description,
            Status = ComplaintStatus.Pending,
            SubmissionDate = now,
            UpdatedAt = now,
            SubmittedByUserId = userId
        };

        // First line of this complaint's history: who sent it and when.
        var log = new ComplaintLog
        {
            ActionDate = now,
            ComplaintNumber = complaintNumber,
            SubmittedBy = user.FullName,
            ActionType = LogActionTypes.Submitted,
            ActionBy = user.FullName,
            Details = subject,
            ActionByUserId = userId
        };

        var created = await _complaintRepository.AddAsync(complaint, log);
        return MapToComplaintDto(created);
    }

    public async Task<IReadOnlyList<ComplaintDto>> GetMyComplaintsAsync(int userId)
    {
        var complaints = await _complaintRepository.GetByUserIdAsync(userId);
        return complaints.Select(MapToComplaintDto).ToList();
    }

    public async Task<IReadOnlyList<ComplaintDto>> GetAllComplaintsAsync()
    {
        var complaints = await _complaintRepository.GetAllAsync();
        return complaints.Select(MapToComplaintDto).ToList();
    }

    public async Task<ComplaintDto> GetComplaintByIdAsync(int complaintId, int requesterUserId, string requesterRole)
    {
        var complaint = await _complaintRepository.GetByIdWithUsersAsync(complaintId);
        if (complaint is null)
        {
            throw new NotFoundException($"Complaint with ID {complaintId} was not found.");
        }

        var isAdmin = string.Equals(requesterRole, Roles.Admin, StringComparison.OrdinalIgnoreCase);
        if (!isAdmin && complaint.SubmittedByUserId != requesterUserId)
        {
            throw new ForbiddenException("You do not have permission to view this complaint.");
        }

        return MapToComplaintDto(complaint);
    }

    public async Task<ComplaintDto> UpdateComplaintStatusAsync(int complaintId, int adminUserId, UpdateComplaintStatusDto request)
    {
        var complaint = await _complaintRepository.GetByIdWithUsersAsync(complaintId);
        if (complaint is null)
        {
            throw new NotFoundException($"Complaint with ID {complaintId} was not found.");
        }

        var targetStatus = ParseStatus(request.Status);
        ValidateStatusTransition(complaint.Status, targetStatus);

        var admin = await GetUserOrThrowAsync(adminUserId);
        var oldStatus = complaint.Status;
        var now = DateTime.UtcNow;

        complaint.Status = targetStatus;
        complaint.UpdatedAt = now;
        complaint.StatusUpdatedByUserId = adminUserId;

        // Record the change in the history: old status -> new status, and which admin did it.
        var log = new ComplaintLog
        {
            ActionDate = now,
            ComplaintNumber = complaint.ComplaintNumber,
            SubmittedBy = complaint.SubmittedByUser?.FullName ?? string.Empty,
            ActionType = LogActionTypes.StatusChange,
            ActionBy = admin.FullName,
            Details = $"{FormatStatus(oldStatus)} \u2192 {FormatStatus(targetStatus)}",
            ComplaintId = complaint.Id,
            ActionByUserId = adminUserId
        };

        await _complaintRepository.UpdateAsync(complaint, log);
        return MapToComplaintDto(complaint);
    }

    // Admin-only (enforced in the controller). Works in every status because it never checks the status.
    public async Task<TimelineEntryDto> AddCommentAsync(int complaintId, int adminUserId, AddCommentDto request)
    {
        var complaint = await _complaintRepository.GetByIdWithUsersAsync(complaintId);
        if (complaint is null)
        {
            throw new NotFoundException($"Complaint with ID {complaintId} was not found.");
        }

        var text = (request.Text ?? string.Empty).Trim();

        if (text.Length == 0)
        {
            throw new BadRequestException("Comment text is required.");
        }

        if (text.Length > 1000)
        {
            throw new BadRequestException("Comment cannot exceed 1000 characters.");
        }

        var admin = await GetUserOrThrowAsync(adminUserId);

        var log = new ComplaintLog
        {
            ActionDate = DateTime.UtcNow,
            ComplaintNumber = complaint.ComplaintNumber,
            SubmittedBy = complaint.SubmittedByUser?.FullName ?? string.Empty,
            ActionType = LogActionTypes.Comment,
            ActionBy = admin.FullName,
            Details = text,
            ComplaintId = complaint.Id,
            ActionByUserId = adminUserId
        };

        await _logRepository.AddAsync(log);
        return MapToTimelineEntry(log);
    }

    public async Task<IReadOnlyList<TimelineEntryDto>> GetTimelineAsync(int complaintId, int requesterUserId, string requesterRole)
    {
        // Reuses the same rule as viewing a complaint: 404 if missing, 403 if it belongs to someone else.
        await GetComplaintByIdAsync(complaintId, requesterUserId, requesterRole);

        var logs = await _logRepository.GetByComplaintIdAsync(complaintId);
        return logs.Select(MapToTimelineEntry).ToList();
    }

    private async Task<User> GetUserOrThrowAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            throw new NotFoundException("User account was not found.");
        }

        return user;
    }

    private async Task<string> GenerateNextComplaintNumberAsync(int year)
    {
        var prefix = $"CMP-{year}-";
        var latestNumber = await _complaintRepository.GetLatestComplaintNumberByPrefixAsync(prefix);

        var nextSequence = 1;
        if (!string.IsNullOrEmpty(latestNumber))
        {
            var suffix = latestNumber[prefix.Length..];
            if (int.TryParse(suffix, out var parsedSequence))
            {
                nextSequence = parsedSequence + 1;
            }
        }

        return $"{prefix}{nextSequence:D4}";
    }

    private static ComplaintStatus ParseStatus(string rawStatus)
    {
        var normalized = rawStatus.Trim();
        return normalized.ToLowerInvariant() switch
        {
            "pending" => ComplaintStatus.Pending,
            "in progress" or "inprogress" => ComplaintStatus.InProgress,
            "resolved" => ComplaintStatus.Resolved,
            _ => throw new BadRequestException("Invalid status. Allowed values are: Pending, In Progress, Resolved.")
        };
    }

    private static void ValidateStatusTransition(ComplaintStatus current, ComplaintStatus next)
    {
        if (current == next)
        {
            throw new BadRequestException($"Complaint is already in '{FormatStatus(current)}' status.");
        }

        var isValid = (current == ComplaintStatus.Pending && next == ComplaintStatus.InProgress) ||
                      (current == ComplaintStatus.InProgress && next == ComplaintStatus.Resolved);

        if (!isValid)
        {
            throw new BadRequestException(
                $"Cannot move complaint from '{FormatStatus(current)}' to '{FormatStatus(next)}'. " +
                "Allowed workflow order is: Pending -> In Progress -> Resolved (no skipping or going backwards).");
        }
    }

    private static string FormatStatus(ComplaintStatus status)
    {
        return status switch
        {
            ComplaintStatus.Pending => "Pending",
            ComplaintStatus.InProgress => "In Progress",
            ComplaintStatus.Resolved => "Resolved",
            _ => status.ToString()
        };
    }

    private static ComplaintDto MapToComplaintDto(Complaint complaint)
    {
        return new ComplaintDto
        {
            Id = complaint.Id,
            ComplaintNumber = complaint.ComplaintNumber,
            Subject = complaint.Subject,
            Description = complaint.Description,
            Status = FormatStatus(complaint.Status),
            SubmissionDate = complaint.SubmissionDate,
            UpdatedAt = complaint.UpdatedAt,
            SubmittedByUserId = complaint.SubmittedByUserId,
            SubmittedByName = complaint.SubmittedByUser?.FullName ?? string.Empty,
            SubmittedByEmail = complaint.SubmittedByUser?.Email ?? string.Empty,
            StatusUpdatedByName = complaint.StatusUpdatedByUser?.FullName
        };
    }

    private static TimelineEntryDto MapToTimelineEntry(ComplaintLog log)
    {
        return new TimelineEntryDto
        {
            Id = log.Id,
            ActionDate = log.ActionDate,
            ComplaintNumber = log.ComplaintNumber,
            SubmittedBy = log.SubmittedBy,
            ActionType = log.ActionType,
            ActionBy = log.ActionBy,
            Details = log.Details
        };
    }
}
