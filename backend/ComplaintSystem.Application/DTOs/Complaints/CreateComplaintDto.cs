using System.ComponentModel.DataAnnotations;

namespace ComplaintSystem.Application.DTOs.Complaints;

// Only accepts Subject and Description; ComplaintNumber, Status, SubmittedBy, and Date are set on the server.
public class CreateComplaintDto
{
    [Required(ErrorMessage = "Subject is required.")]
    [MaxLength(150, ErrorMessage = "Subject cannot exceed 150 characters.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    public string Description { get; set; } = string.Empty;
}
