namespace NoCodeRequests.Application.DTOs.Auth;

public record AuthUserResponse(
    Guid Id,
    string FullName,
    string Email,
    string Role);