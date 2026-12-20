using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoCodeRequests.Application.DTOs.Submissions;
using NoCodeRequests.Application.Interfaces;

namespace NoCodeRequests.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SubmissionsController(ISubmissionService submissionService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SubmissionDetailResponse>> GetById(Guid id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var result = await submissionService.GetByIdAsync(id, userId, role, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<SubmissionDetailResponse>> Create(
        [FromBody] CreateSubmissionRequest request,
        CancellationToken ct)
    {
        var created = await submissionService.CreateAsync(request, GetCurrentUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SubmissionDetailResponse>> UpdateDraft(
        Guid id,
        [FromBody] UpdateSubmissionRequest request,
        CancellationToken ct)
    {
        var updated = await submissionService.UpdateDraftAsync(id, request, GetCurrentUserId(), ct);
        return Ok(updated);
    }

    [HttpPost("{id:guid}/submit")]
    public async Task<ActionResult<SubmissionDetailResponse>> Submit(Guid id, CancellationToken ct)
    {
        var submitted = await submissionService.SubmitAsync(id, GetCurrentUserId(), ct);
        return Ok(submitted);
    }

    private Guid GetCurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!Guid.TryParse(sub, out var userId))
            throw new UnauthorizedAccessException("Geçersiz kullanıcı token'ı.");

        return userId;
    }
}