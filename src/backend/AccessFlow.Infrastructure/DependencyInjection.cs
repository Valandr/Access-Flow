using AccessFlow.Application.Abstractions;
using AccessFlow.Infrastructure.Configuration;
using AccessFlow.Infrastructure.Caching;
using AccessFlow.Infrastructure.Persistence;
using AccessFlow.Infrastructure.Persistence.Postgres;
using AccessFlow.Infrastructure.Security;
using AccessFlow.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AccessFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var options = new InfrastructureOptions
        {
            PostgresConnectionString = configuration.GetConnectionString("Postgres") ?? string.Empty,
            RedisConnectionString = configuration.GetConnectionString("Redis") ?? string.Empty,
            ApplyMigrationsOnStartup = bool.TryParse(configuration["Infrastructure:ApplyMigrationsOnStartup"], out var applyMigrationsOnStartup) && applyMigrationsOnStartup,
            SeedDemoData = !bool.TryParse(configuration["Infrastructure:SeedDemoData"], out var seedDemoData) || seedDemoData
        };

        services.AddSingleton(options);

        if (string.IsNullOrWhiteSpace(options.PostgresConnectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:Postgres must be configured.");
        }

        services.AddDbContext<AccessFlowDbContext>(dbOptions =>
        {
            dbOptions.UseNpgsql(options.PostgresConnectionString);
        });
        services.AddScoped<AccessFlowDbInitializer>();
        services.AddDistributedMemoryCache();

        if (!string.IsNullOrWhiteSpace(options.RedisConnectionString))
        {
            services.AddStackExchangeRedisCache(cacheOptions => cacheOptions.Configuration = options.RedisConnectionString);
        }

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IResourceCatalogCache, RedisResourceCatalogCache>();
        services.AddScoped<IUserRepository, PostgresUserRepository>();
        services.AddScoped<IResourceRepository, PostgresResourceRepository>();
        services.AddScoped<IAccessRequestRepository, PostgresAccessRequestRepository>();
        services.AddScoped<IAuditLogRepository, PostgresAuditLogRepository>();

        return services;
    }
}
