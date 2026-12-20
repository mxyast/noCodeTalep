using System.ComponentModel.DataAnnotations;

namespace NoCodeRequests.Application.DTOs.Forms;

public record UpdateFormRequest(
    [Required, MaxLength(200)] string Name,
    [MaxLength(1000)] string? Description,
    bool IsActive,
    [Required, MinLength(1)] List<FormFieldSchemaDto> Fields);
