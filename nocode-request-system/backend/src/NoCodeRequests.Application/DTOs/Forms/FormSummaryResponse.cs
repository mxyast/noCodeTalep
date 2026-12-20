namespace NoCodeRequests.Application.DTOs.Forms;

public record FormSummaryResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    int FieldCount,
    DateTime CreatedAt,
    DateTime UpdatedAt);
