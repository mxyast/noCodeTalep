namespace NoCodeRequests.Application.DTOs.Auth;

public record LoginResponse(
    string Token,
    AuthUserResponse User);