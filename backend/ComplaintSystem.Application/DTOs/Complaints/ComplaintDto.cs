namespace ComplaintSystem.Application.DTOs.Complaints;

// Flattened DTO sent to the frontend; avoids exposing User entity graphs or password hashes.
public class ComplaintDto
{
    public int Id { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime SubmissionDate { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int SubmittedByUserId { get; set; }
    public string SubmittedByName { get; set; } = string.Empty;
    public string SubmittedByEmail { get; set; } = string.Empty;
    public string? StatusUpdatedByName { get; set; }
}
