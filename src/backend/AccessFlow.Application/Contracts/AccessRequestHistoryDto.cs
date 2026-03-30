using AccessFlow.Domain.Enums;

namespace AccessFlow.Application.Contracts;

public sealed record AccessRequestHistoryDto(
    Guid Id,
    string Action,
    Guid PerformedByUserId,
    UserRole PerformedByRole,
    DateTime OccurredAtUtc,
    AccessRequestStatus FromStatus,
    AccessRequestStatus ToStatus,
    string? Comment);
