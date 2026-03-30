using AccessFlow.Domain.Enums;

namespace AccessFlow.Application.Contracts;

public sealed record AccessRequestDto(
    Guid Id,
    string RequestNumber,
    Guid EmployeeId,
    string EmployeeEmail,
    string EmployeeFullName,
    Guid ResourceId,
    string ResourceCode,
    string ResourceName,
    string BusinessJustification,
    AccessRequestStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? SubmittedAtUtc,
    DateTime? ReviewedAtUtc,
    string? ReviewComment,
    IReadOnlyCollection<AccessRequestHistoryDto> History);
