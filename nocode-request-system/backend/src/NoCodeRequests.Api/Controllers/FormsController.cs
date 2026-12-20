using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoCodeRequests.Application.DTOs.Forms;
using NoCodeRequests.Application.Interfaces;

namespace NoCodeRequests.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FormsController(IFormDefinitionService formService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<FormSummaryResponse>>> GetAll(CancellationToken ct)
    {
        var forms = await formService.GetAllAsync(User.IsInRole("Admin"), ct);
        return Ok(forms);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FormDetailResponse>> GetById(Guid id, CancellationToken ct)
    {
        var form = await formService.GetByIdAsync(id, User.IsInRole("Admin"), ct);
        return Ok(form);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<FormDetailResponse>> Create(
        [FromBody] CreateFormRequest request,
        CancellationToken ct)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!Guid.TryParse(sub, out var adminUserId))
            return Unauthorized();

        var created = await formService.CreateAsync(request, adminUserId, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FormDetailResponse>> Update(
        Guid id,
        [FromBody] UpdateFormRequest request,
        CancellationToken ct)
    {
        var updated = await formService.UpdateAsync(id, request, ct);
        return Ok(updated);
    }
}