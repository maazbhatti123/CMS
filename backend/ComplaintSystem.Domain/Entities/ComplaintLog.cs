namespace ComplaintSystem.Domain.Entities;

// One row = one thing that happened to a complaint (submitted, comment, status change).
// Rows are only ever added, never edited or deleted, so the history can be trusted.
public class ComplaintLog
{
    public int Id { get; set; }

    // Set by the server in UTC, never typed by a person.
    public DateTime ActionDate { get; set; }

    // Readable copies so the table can be understood without joining other tables.
    public string ComplaintNumber { get; set; } = string.Empty;
    public string SubmittedBy { get; set; } = string.Empty;

    // Exactly one of: "Submitted", "Comment", "Status Change" (see LogActionTypes).
    public string ActionType { get; set; } = string.Empty;

    // Name of the person who did the action (the user for "Submitted", an admin otherwise).
    public string ActionBy { get; set; } = string.Empty;

    // The subject, the comment text, or "Pending -> In Progress" style text.
    public string Details { get; set; } = string.Empty;

    // Links that keep the data safe: the database refuses rows pointing at nothing.
    public int ComplaintId { get; set; }
    public Complaint Complaint { get; set; } = null!;

    public int ActionByUserId { get; set; }
    public User ActionByUser { get; set; } = null!;
}
