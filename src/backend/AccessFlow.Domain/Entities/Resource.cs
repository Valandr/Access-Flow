using AccessFlow.Domain.Abstractions;
using AccessFlow.Domain.Exceptions;

namespace AccessFlow.Domain.Entities;

public sealed class Resource : Entity, IAggregateRoot
{
    private Resource()
    {
        Code = string.Empty;
        Name = string.Empty;
        Description = string.Empty;
    }

    public Resource(string code, string name, string description, DateTime createdAtUtc)
    {
        Code = RequireText(code, nameof(code), 50).ToUpperInvariant();
        Name = RequireText(name, nameof(name), 120);
        Description = RequireText(description, nameof(description), 400);
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
        IsActive = true;
    }

    public string Code { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public void Update(string code, string name, string description, bool isActive, DateTime updatedAtUtc)
    {
        Code = RequireText(code, nameof(code), 50).ToUpperInvariant();
        Name = RequireText(name, nameof(name), 120);
        Description = RequireText(description, nameof(description), 400);
        IsActive = isActive;
        UpdatedAtUtc = updatedAtUtc;
    }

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
