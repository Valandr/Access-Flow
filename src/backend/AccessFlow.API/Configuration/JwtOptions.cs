namespace AccessFlow.API.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public const string DevelopmentSigningKey = "change-this-development-key-with-at-least-32-characters";
    public const int MinimumSigningKeyLength = 32;

    public string Issuer { get; init; } = string.Empty;

    public string Audience { get; init; } = string.Empty;

    public string SigningKey { get; init; } = string.Empty;

    public void Validate(string environmentName)
    {
        if (string.IsNullOrWhiteSpace(Issuer))
        {
            throw new InvalidOperationException("Jwt:Issuer must be configured.");
        }

        if (string.IsNullOrWhiteSpace(Audience))
        {
            throw new InvalidOperationException("Jwt:Audience must be configured.");
        }

        if (string.IsNullOrWhiteSpace(SigningKey))
        {
            throw new InvalidOperationException("Jwt:SigningKey must be configured.");
        }

        if (SigningKey.Length < MinimumSigningKeyLength)
        {
            throw new InvalidOperationException($"Jwt:SigningKey must contain at least {MinimumSigningKeyLength} characters.");
        }

        var isDevelopment = string.Equals(environmentName, "Development", StringComparison.OrdinalIgnoreCase);

        if (!isDevelopment && string.Equals(SigningKey, DevelopmentSigningKey, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Jwt:SigningKey is still using the development fallback key. Configure a unique secret before starting this environment.");
        }
    }
}
