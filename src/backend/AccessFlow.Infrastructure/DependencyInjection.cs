using AccessFlow.Application.Abstractions;
using AccessFlow.Infrastructure.Configuration;
using AccessFlow.Infrastructure.Caching;
using AccessFlow.Infrastructure.Persistence;
using AccessFlow.Infrastructure.Persistence.SqlServer;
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
            SqlServerConnectionString = configuration.GetConnectionString("SqlServer") ?? string.Empty,
            RedisConnectionString = configuration.GetConnectionString("Redis") ?? string.Empty,
            ApplyMigrationsOnStartup = bool.TryParse(configuration["Infrastructure:ApplyMigrationsOnStartup"], out var applyMigrationsOnStartup) && applyMigrationsOnStartup,
            SeedDemoData = !bool.TryParse(configuration["Infrastructure:SeedDemoData"], out var seedDemoData) || seedDemoData
        };

        services.AddSingleton(options);

        if (string.IsNullOrWhiteSpace(options.SqlServerConnectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:SqlServer must be configured.");
        }

        services.AddDbContext<AccessFlowDbContext>(dbOptions =>
        {
            dbOptions.UseSqlServer(options.SqlServerConnectionString);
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
        services.AddScoped<IUserRepository, SqlUserRepository>();
        services.AddScoped<IResourceRepository, SqlResourceRepository>();
        services.AddScoped<IAccessRequestRepository, SqlAccessRequestRepository>();
        services.AddScoped<IAuditLogRepository, SqlAuditLogRepository>();

        return services;
    }
}
