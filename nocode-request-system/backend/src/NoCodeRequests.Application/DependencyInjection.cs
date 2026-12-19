using Microsoft.Extensions.DependencyInjection;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Application.Services;

namespace NoCodeRequests.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
