namespace AccessFlow.Infrastructure.Configuration;

public sealed class InfrastructureOptions
{
    public string SqlServerConnectionString { get; init; } = string.Empty;

    public string RedisConnectionString { get; init; } = string.Empty;

    public bool ApplyMigrationsOnStartup { get; init; }

    public bool SeedDemoData { get; init; } = true;
}
