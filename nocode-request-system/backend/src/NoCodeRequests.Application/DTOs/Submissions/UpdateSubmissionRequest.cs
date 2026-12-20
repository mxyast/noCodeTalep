using System.Text.Json;

namespace NoCodeRequests.Application.DTOs.Submissions;

public record UpdateSubmissionRequest(JsonElement Data);