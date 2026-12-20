using Microsoft.Extensions.DependencyInjection;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Application.Services;

namespace NoCodeRequests.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IFormDefinitionService, FormDefinitionService>();
        services.AddScoped<IDynamicFormValidator, DynamicFormValidator>();
    services.AddScoped<ISubmissionService, SubmissionService>();
        return services;
    }
}
