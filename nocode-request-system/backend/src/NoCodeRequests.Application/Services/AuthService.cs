using NoCodeRequests.Application.DTOs.Auth;
using NoCodeRequests.Application.Interfaces;

namespace NoCodeRequests.Application.Services;



public class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(email, ct);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("E-posta veya şifre hatalı.");

        var token = jwtTokenGenerator.GenerateToken(user);
        var userDto = new AuthUserResponse(user.Id, user.FullName, user.Email, user.Role.ToString());

        return new LoginResponse(token, userDto);
    }

    public async Task<AuthUserResponse> GetMeAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new KeyNotFoundException("Kullanıcı bulunamadı.");

        return new AuthUserResponse(user.Id, user.FullName, user.Email, user.Role.ToString());
    }
}