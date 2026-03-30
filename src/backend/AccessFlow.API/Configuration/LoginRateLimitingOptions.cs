namespace AccessFlow.API.Configuration;

public sealed class LoginRateLimitingOptions
{
    public const string SectionName = "RateLimiting:Login";

    public int PermitLimit { get; init; } = 5;

    public int WindowSeconds { get; init; } = 60;

    public int QueueLimit { get; init; } = 0;
}
