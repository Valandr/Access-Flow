using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using AccessFlow.API.Configuration;
using AccessFlow.API.ErrorHandling;
using AccessFlow.API.Middleware;
using AccessFlow.API.Security;
using AccessFlow.API.Services;
using AccessFlow.Application;
using AccessFlow.Application.Abstractions;
using AccessFlow.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlow.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        var loginRateLimitingOptions = configuration.GetSection(LoginRateLimitingOptions.SectionName).Get<LoginRateLimitingOptions>() ?? new LoginRateLimitingOptions();
        jwtOptions.Validate(environment.EnvironmentName);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddApplication();
        services.AddInfrastructure(configuration);
        services.AddSingleton<JwtTokenIssuer>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<LoginRateLimitingOptions>(configuration.GetSection(LoginRateLimitingOptions.SectionName));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var key = Encoding.UTF8.GetBytes(jwtOptions.SigningKey);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization();
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("login", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = loginRateLimitingOptions.PermitLimit,
                        Window = TimeSpan.FromSeconds(loginRateLimitingOptions.WindowSeconds),
                        QueueLimit = loginRateLimitingOptions.QueueLimit,
                        AutoReplenishment = true
                    }));
        });
        services.AddCors(options =>
        {
            options.AddPolicy("frontend", policy =>
            {
                var origins = configuration["API_CORS_ORIGINS"]?
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    ?? [];

                policy.WithOrigins(origins.Length > 0 ? origins : ["http://localhost:5173"])
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .Select(entry => new
                    {
                        field = entry.Key,
                        messages = entry.Value!.Errors.Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? "Invalid value." : error.ErrorMessage).ToArray()
                    })
                    .ToArray();

                return new BadRequestObjectResult(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed",
                    Detail = "One or more request fields are invalid.",
                    Extensions =
                    {
                        ["errors"] = errors,
                        ["traceId"] = context.HttpContext.TraceIdentifier
                    }
                });
            };
        });
        services.AddEndpointsApiExplorer();
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("API running"), tags: ["live"])
            .AddDbContextCheck<AccessFlow.Infrastructure.Persistence.AccessFlowDbContext>("postgres", tags: ["ready"]);

        return services;
    }

    public static WebApplication MapApiPipeline(this WebApplication app)
    {
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        });
        app.UseExceptionHandler();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<SecurityHeadersMiddleware>();
        app.UseHttpsRedirection();
        app.UseCors("frontend");
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health/live", CreateHealthCheckOptions("live"));
        app.MapHealthChecks("/health/ready", CreateHealthCheckOptions("ready"));
        app.MapHealthChecks("/health", CreateHealthCheckOptions());

        return app;
    }

    private static HealthCheckOptions CreateHealthCheckOptions(params string[] tags)
    {
        return new HealthCheckOptions
        {
            Predicate = tags.Length == 0
                ? _ => true
                : check => check.Tags.Any(tags.Contains),
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";

                var payload = new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(entry => new
                    {
                        name = entry.Key,
                        status = entry.Value.Status.ToString()
                    })
                };

                await context.Response.WriteAsJsonAsync(payload);
            }
        };
    }
}
