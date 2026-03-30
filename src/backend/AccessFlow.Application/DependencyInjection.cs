using Microsoft.Extensions.DependencyInjection;
using AccessFlow.Application.AccessRequests;
using AccessFlow.Application.Audit;
using AccessFlow.Application.Auth;
using AccessFlow.Application.Resources;

namespace AccessFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<ResourceService>();
        services.AddScoped<AccessRequestService>();
        services.AddScoped<AuditService>();

        return services;
    }
}
