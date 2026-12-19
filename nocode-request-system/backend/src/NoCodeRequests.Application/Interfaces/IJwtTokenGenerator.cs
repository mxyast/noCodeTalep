using NoCodeRequests.Domain.Entities;

namespace NoCodeRequests.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
