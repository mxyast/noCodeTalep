namespace NoCodeRequests.Application.DTOs.Submissions;

public record SubmissionFilterQuery(
    string? Search,
    Guid? FormDefinitionId,
    string? Status);