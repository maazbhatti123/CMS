using ComplaintSystem.Domain.Enums;

namespace ComplaintSystem.Domain.Entities;

// Core business entity representing a citizen/user complaint.
public class Complaint
{
    public int Id { get; set; }

    // Human-readable unique ticket code such as CMP-2026-0001.
    public string ComplaintNumber { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // Every new complaint begins in Pending state.
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Pending;

    // Server-controlled timestamps prevent clients from faking submission dates.
    public DateTime SubmissionDate { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Foreign key linking the complaint to the user who submitted it.
    public int SubmittedByUserId { get; set; }
    public User SubmittedByUser { get; set; } = null!;

    // Tracks which Admin last updated the status (null while still Pending).
    public int? StatusUpdatedByUserId { get; set; }
    public User? StatusUpdatedByUser { get; set; }
}
