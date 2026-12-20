namespace NoCodeRequests.Application.DTOs.Forms;

public record FormDetailResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    List<FormFieldSchemaDto> Fields,
    DateTime CreatedAt,
    DateTime UpdatedAt);
