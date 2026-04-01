using AccessFlow.Domain.Abstractions;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;

namespace AccessFlow.Domain.Entities;

public sealed class AccessRequest : Entity, IAggregateRoot
{
    private readonly List<AccessRequestHistoryEntry> _history = [];
    private readonly List<AccessRequestHistoryEntry> _pendingHistory = [];

    private AccessRequest()
    {
        RequestNumber = string.Empty;
        BusinessJustification = string.Empty;
    }

    public AccessRequest(
        string requestNumber,
        Guid employeeId,
        Guid resourceId,
        string justification,
        DateTime createdAtUtc,
        UserRole actorRole)
    {
        RequestNumber = RequireText(requestNumber, nameof(requestNumber), 30);
        EmployeeId = employeeId;
        ResourceId = resourceId;
        BusinessJustification = RequireText(justification, nameof(justification), 500);
        Status = AccessRequestStatus.Draft;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;

        AddHistory("Created", employeeId, actorRole, createdAtUtc, AccessRequestStatus.Draft, AccessRequestStatus.Draft, null);
    }

    public string RequestNumber { get; private set; }

    public Guid EmployeeId { get; private set; }

    public Guid ResourceId { get; private set; }

    public string BusinessJustification { get; private set; }

    public AccessRequestStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public DateTime? SubmittedAtUtc { get; private set; }

    public DateTime? ReviewedAtUtc { get; private set; }

    public string? ReviewComment { get; private set; }

    public IReadOnlyCollection<AccessRequestHistoryEntry> History => _history.Concat(_pendingHistory).OrderBy(entry => entry.OccurredAtUtc).ToArray();

    public void LoadHistory(IEnumerable<AccessRequestHistoryEntry> historyEntries)
    {
        _history.Clear();
        _history.AddRange(historyEntries.OrderBy(entry => entry.OccurredAtUtc));
        _pendingHistory.Clear();
    }

    public void UpdateDraft(Guid actorUserId, string justification, DateTime occurredAtUtc)
    {
        EnsureOwner(actorUserId);
        EnsureStatus(AccessRequestStatus.Draft);

        BusinessJustification = RequireText(justification, nameof(justification), 500);
        UpdatedAtUtc = occurredAtUtc;

        AddHistory("Draft updated", actorUserId, UserRole.Employee, occurredAtUtc, Status, Status, null);
    }

    public void Submit(Guid actorUserId, UserRole actorRole, DateTime occurredAtUtc)
    {
        EnsureOwner(actorUserId);
        EnsureStatus(AccessRequestStatus.Draft);

        var previousStatus = Status;
        Status = AccessRequestStatus.Submitted;
        SubmittedAtUtc = occurredAtUtc;
        UpdatedAtUtc = occurredAtUtc;

        AddHistory("Submitted", actorUserId, actorRole, occurredAtUtc, previousStatus, Status, null);
    }

    public void Approve(Guid actorUserId, UserRole actorRole, DateTime occurredAtUtc, string? comment)
    {
        EnsureReviewer(actorUserId, actorRole);
        EnsureStatus(AccessRequestStatus.Submitted);

        var previousStatus = Status;
        Status = AccessRequestStatus.Approved;
        ReviewedAtUtc = occurredAtUtc;
        UpdatedAtUtc = occurredAtUtc;
        ReviewComment = NormalizeOptional(comment, 500);

        AddHistory("Approved", actorUserId, actorRole, occurredAtUtc, previousStatus, Status, ReviewComment);
    }

    public void Reject(Guid actorUserId, UserRole actorRole, DateTime occurredAtUtc, string comment)
    {
        EnsureReviewer(actorUserId, actorRole);
        EnsureStatus(AccessRequestStatus.Submitted);

        var normalizedComment = RequireText(comment, nameof(comment), 500);
        var previousStatus = Status;

        Status = AccessRequestStatus.Rejected;
        ReviewedAtUtc = occurredAtUtc;
        UpdatedAtUtc = occurredAtUtc;
        ReviewComment = normalizedComment;

        AddHistory("Rejected", actorUserId, actorRole, occurredAtUtc, previousStatus, Status, normalizedComment);
    }

    public void Cancel(Guid actorUserId, UserRole actorRole, DateTime occurredAtUtc, string? comment)
    {
        EnsureOwner(actorUserId);

        if (Status is AccessRequestStatus.Approved or AccessRequestStatus.Rejected or AccessRequestStatus.Cancelled)
        {
            throw new DomainRuleViolationException($"A request in status {Status} cannot be cancelled.");
        }

        var previousStatus = Status;
        Status = AccessRequestStatus.Cancelled;
        UpdatedAtUtc = occurredAtUtc;
        ReviewComment = NormalizeOptional(comment, 500);

        AddHistory("Cancelled", actorUserId, actorRole, occurredAtUtc, previousStatus, Status, ReviewComment);
    }

    public IReadOnlyCollection<AccessRequestHistoryEntry> FlushHistory()
    {
        var snapshot = _pendingHistory.ToArray();
        _history.AddRange(snapshot);
        _pendingHistory.Clear();
        return snapshot;
    }

    private void EnsureOwner(Guid actorUserId)
    {
        if (actorUserId != EmployeeId)
        {
            throw new DomainRuleViolationException("Only the request owner can perform this action.");
        }
    }

    private void EnsureReviewer(Guid actorUserId, UserRole actorRole)
    {
        if (actorRole is not (UserRole.Manager or UserRole.Admin))
        {
            throw new DomainRuleViolationException("Only managers and admins can review requests.");
        }

        if (actorUserId == EmployeeId)
        {
            throw new DomainRuleViolationException("A requester cannot review their own request.");
        }
    }

    private void EnsureStatus(AccessRequestStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new DomainRuleViolationException($"Expected request status {expectedStatus}, current status is {Status}.");
        }
    }

    private void AddHistory(
        string action,
        Guid actorUserId,
        UserRole actorRole,
        DateTime occurredAtUtc,
        AccessRequestStatus fromStatus,
        AccessRequestStatus toStatus,
        string? comment)
    {
        _pendingHistory.Add(new AccessRequestHistoryEntry(Id, action, actorUserId, actorRole, occurredAtUtc, fromStatus, toStatus, comment));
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
