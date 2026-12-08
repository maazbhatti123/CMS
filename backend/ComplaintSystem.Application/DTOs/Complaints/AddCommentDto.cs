using System.ComponentModel.DataAnnotations;

namespace ComplaintSystem.Application.DTOs.Complaints;

// Only the comment text comes from the client; who wrote it and when are set by the server.
public class AddCommentDto
{
    [Required(ErrorMessage = "Comment text is required.")]
    [MaxLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
    public string Text { get; set; } = string.Empty;
}
