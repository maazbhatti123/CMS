using ComplaintSystem.Application.Services;
using ComplaintSystem.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ComplaintSystem.Application;

// Registers Application layer services with Dependency Injection.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IComplaintService, ComplaintService>();

        return services;
    }
}
