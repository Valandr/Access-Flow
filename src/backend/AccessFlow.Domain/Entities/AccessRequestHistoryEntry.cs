using AccessFlow.Domain.Abstractions;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;

namespace AccessFlow.Domain.Entities;

public sealed class AccessRequestHistoryEntry : Entity
{
    private AccessRequestHistoryEntry()
    {
        Action = string.Empty;
    }

    public AccessRequestHistoryEntry(
        Guid accessRequestId,
        string action,
        Guid performedByUserId,
        UserRole performedByRole,
        DateTime occurredAtUtc,
        AccessRequestStatus fromStatus,
        AccessRequestStatus toStatus,
        string? comment)
    {
        AccessRequestId = accessRequestId;
        Action = RequireText(action, nameof(action), 100);
        PerformedByUserId = performedByUserId;
        PerformedByRole = performedByRole;
        OccurredAtUtc = occurredAtUtc;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Comment = NormalizeOptional(comment, 500);
    }

    public Guid AccessRequestId { get; private set; }

    public string Action { get; private set; }

    public Guid PerformedByUserId { get; private set; }

    public UserRole PerformedByRole { get; private set; }

    public DateTime OccurredAtUtc { get; private set; }

    public AccessRequestStatus FromStatus { get; private set; }

    public AccessRequestStatus ToStatus { get; private set; }

    public string? Comment { get; private set; }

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

    private static string? NormalizeOptional(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();

        if (trimmed.Length > maxLength)
        {
            throw new DomainRuleViolationException($"Optional text exceeds the maximum allowed length of {maxLength} characters.");
        }

        return trimmed;
    }
}
