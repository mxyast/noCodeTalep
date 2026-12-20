using System.Text.Json;
using NoCodeRequests.Application.DTOs.Forms;

namespace NoCodeRequests.Application.DTOs.Submissions;

public record SubmissionDetailResponse(
    Guid Id,
    Guid FormDefinitionId,
    string FormName,
    Guid SubmittedByUserId,
    string SubmittedByName,
    string Status,
    JsonElement Data,
    List<FormFieldSchemaDto> Fields,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? SubmittedAt,
    List<SubmissionHistoryItemResponse> Histories);