using System.ComponentModel.DataAnnotations;

namespace ComplaintSystem.Application.DTOs.Complaints;

// Carries the requested next status when an Admin updates a complaint.
public class UpdateComplaintStatusDto
{
    [Required(ErrorMessage = "Status is required.")]
    public string Status { get; set; } = string.Empty;
}
