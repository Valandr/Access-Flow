using AccessFlow.Domain.Abstractions;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;

namespace AccessFlow.Domain.Entities;

public sealed class AuditLogEntry : Entity
{
    private AuditLogEntry()
    {
        Action = string.Empty;
        EntityType = string.Empty;
        Details = string.Empty;
    }

    public AuditLogEntry(
        string action,
        string entityType,
        Guid entityId,
        Guid actorUserId,
        UserRole actorRole,
        DateTime occurredAtUtc,
        string details)
    {
        Action = RequireText(action, nameof(action), 100);
        EntityType = RequireText(entityType, nameof(entityType), 100);
        EntityId = entityId;
        ActorUserId = actorUserId;
        ActorRole = actorRole;
        OccurredAtUtc = occurredAtUtc;
        Details = RequireText(details, nameof(details), 1000);
    }

    public string Action { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public Guid ActorUserId { get; private set; }

    public UserRole ActorRole { get; private set; }

    public DateTime OccurredAtUtc { get; private set; }

    public string Details { get; private set; }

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
