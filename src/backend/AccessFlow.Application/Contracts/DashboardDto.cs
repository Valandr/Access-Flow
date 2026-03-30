using AccessFlow.Domain.Enums;

namespace AccessFlow.Application.Contracts;

public sealed record DashboardDto(
    IReadOnlyDictionary<AccessRequestStatus, int> RequestCounts,
    int ActiveResources,
    IReadOnlyCollection<AuditLogDto> RecentAuditEntries);
