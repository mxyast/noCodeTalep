using NoCodeRequests.Application.DTOs.Auth;

namespace NoCodeRequests.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthUserResponse> GetMeAsync(Guid userId, CancellationToken ct = default);
}