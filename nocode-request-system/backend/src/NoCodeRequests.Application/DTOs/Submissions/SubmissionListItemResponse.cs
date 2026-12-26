namespace NoCodeRequests.Application.DTOs.Submissions;

public record SubmissionListItemResponse(
    Guid Id,
    Guid FormDefinitionId,
    string FormName,
    Guid SubmittedByUserId,
    string SubmittedByName,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? SubmittedAt);