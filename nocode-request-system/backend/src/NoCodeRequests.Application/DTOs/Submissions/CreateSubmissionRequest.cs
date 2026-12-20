using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace NoCodeRequests.Application.DTOs.Submissions;

public record CreateSubmissionRequest(
    [Required] Guid FormDefinitionId,
    JsonElement Data,
    bool SaveAsDraft);