using AccessFlow.Domain.Abstractions;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;

namespace AccessFlow.Domain.Entities;

public sealed class UserAccount : Entity, IAggregateRoot
{
    private UserAccount()
    {
        Email = string.Empty;
        FullName = string.Empty;
        PasswordHash = string.Empty;
    }

    public UserAccount(string email, string fullName, UserRole role, string passwordHash)
    {
        Email = RequireText(email, nameof(email), 200).ToLowerInvariant();
        FullName = RequireText(fullName, nameof(fullName), 200);
        Role = role;
        PasswordHash = RequireText(passwordHash, nameof(passwordHash), 500);
    }

    public string Email { get; private set; }

    public string FullName { get; private set; }

    public UserRole Role { get; private set; }

    public string PasswordHash { get; private set; }

    private static string RequireText(string value, string paramName, int maxLength)
    {
        var trimmed = value.Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new DomainRuleViolationException($"{paramName} is required.");
        }

        if (trimmed.Length > maxLength)
        {
            throw new DomainRuleViolationException($"{paramName} exceeds the maximum allowed length of {maxLength} characters.");
        }

        return trimmed;
    }
}
