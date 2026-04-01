using AccessFlow.API.Extensions;
using AccessFlow.Infrastructure.Configuration;
using AccessFlow.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddApiServices(builder.Configuration, builder.Environment);

var app = builder.Build();
var migrateOnly = args.Contains("--migrate-only", StringComparer.OrdinalIgnoreCase);

await using (var scope = app.Services.CreateAsyncScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<AccessFlowDbInitializer>();
    var infrastructureOptions = scope.ServiceProvider.GetRequiredService<InfrastructureOptions>();

    if (migrateOnly)
    {
        await initializer.InitializeAsync();
        return;
    }

    if (infrastructureOptions.ApplyMigrationsOnStartup)
    {
        await initializer.InitializeAsync();
    }
}

app.MapApiPipeline();

app.Run();
