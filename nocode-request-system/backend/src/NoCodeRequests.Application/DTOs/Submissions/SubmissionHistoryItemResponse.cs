namespace NoCodeRequests.Application.DTOs.Submissions;

public record SubmissionHistoryItemResponse(
    Guid Id,
    string ActorName,
    string Action,
    string? FromStatus,
    string ToStatus,
    string? Comment,
    DateTime CreatedAt);