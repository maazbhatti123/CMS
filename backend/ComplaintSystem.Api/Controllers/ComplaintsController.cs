using System.Security.Claims;
using ComplaintSystem.Application.DTOs.Complaints;
using ComplaintSystem.Application.Services.Interfaces;
using ComplaintSystem.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComplaintSystem.Api.Controllers;

// All endpoints require a valid JWT token; role attributes enforce User vs Admin access.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComplaintsController : ControllerBase
{
    private readonly IComplaintService _complaintService;

    public ComplaintsController(IComplaintService complaintService)
    {
        _complaintService = complaintService;
    }

    [HttpPost]
    [Authorize(Roles = Roles.User)]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateComplaintDto request)
    {
        var userId = GetCurrentUserId();
        var created = await _complaintService.CreateComplaintAsync(userId, request);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("mine")]
    [Authorize(Roles = Roles.User)]
    [ProducesResponseType(typeof(IReadOnlyList<ComplaintDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMine()
    {
        var userId = GetCurrentUserId();
        var complaints = await _complaintService.GetMyComplaintsAsync(userId);
        return Ok(complaints);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(IReadOnlyList<ComplaintDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll()
    {
        var complaints = await _complaintService.GetAllComplaintsAsync();
        return Ok(complaints);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetCurrentUserId();
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var complaint = await _complaintService.GetComplaintByIdAsync(id, userId, role);
        return Ok(complaint);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateComplaintStatusDto request)
    {
        var adminUserId = GetCurrentUserId();
        var updated = await _complaintService.UpdateComplaintStatusAsync(id, adminUserId, request);
        return Ok(updated);
    }

    [HttpPost("{id:int}/comments")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(TimelineEntryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddComment(int id, [FromBody] AddCommentDto request)
    {
        var adminUserId = GetCurrentUserId();
        var created = await _complaintService.AddCommentAsync(id, adminUserId, request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpGet("{id:int}/timeline")]
    [ProducesResponseType(typeof(IReadOnlyList<TimelineEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTimeline(int id)
    {
        var userId = GetCurrentUserId();
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var entries = await _complaintService.GetTimelineAsync(id, userId, role);
        return Ok(entries);
    }

    private int GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var id)
            ? id
            : throw new UnauthorizedAccessException("Invalid user token.");
    }
}
