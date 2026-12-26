using System.ComponentModel.DataAnnotations;

namespace NoCodeRequests.Application.DTOs.Submissions;

public record ApprovalDecisionRequest(
    [MaxLength(1000)] string? Comment);