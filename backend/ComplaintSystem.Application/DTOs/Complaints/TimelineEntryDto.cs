namespace ComplaintSystem.Application.DTOs.Complaints;

// One line of a complaint's history, as sent to the frontend.
public class TimelineEntryDto
{
    public int Id { get; set; }
    public DateTime ActionDate { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public string SubmittedBy { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string ActionBy { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
