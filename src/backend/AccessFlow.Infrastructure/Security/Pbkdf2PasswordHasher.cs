using System.Security.Cryptography;
using AccessFlow.Application.Abstractions;

namespace AccessFlow.Infrastructure.Security;

public sealed class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const string Prefix = "pbkdf2";
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int IterationCount = 100_000;

    public string Hash(string plainText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plainText);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(plainText, salt, IterationCount, HashAlgorithmName.SHA256, KeySize);

        return string.Join(
            '$',
            Prefix,
            IterationCount,
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }

    public bool Verify(string plainText, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plainText);

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }

        return IsPbkdf2Hash(passwordHash)
            ? VerifyPbkdf2(plainText, passwordHash)
            : VerifyLegacySha256(plainText, passwordHash);
    }

    private static bool IsPbkdf2Hash(string passwordHash)
    {
        return passwordHash.StartsWith($"{Prefix}$", StringComparison.Ordinal);
    }

    private static bool VerifyPbkdf2(string plainText, string passwordHash)
    {
        var segments = passwordHash.Split('$', StringSplitOptions.None);

        if (segments.Length != 4 || !int.TryParse(segments[1], out var iterationCount))
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(segments[2]);
            var expectedHash = Convert.FromBase64String(segments[3]);
            var candidateHash = Rfc2898DeriveBytes.Pbkdf2(plainText, salt, iterationCount, HashAlgorithmName.SHA256, expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(candidateHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static bool VerifyLegacySha256(string plainText, string passwordHash)
    {
        try
        {
            using var sha = SHA256.Create();
            var candidateHash = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(plainText));
            var expectedHash = Convert.FromBase64String(passwordHash);

            return CryptographicOperations.FixedTimeEquals(candidateHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
