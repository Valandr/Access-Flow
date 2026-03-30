using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Application.Contracts;
using AccessFlow.Domain.Enums;
using System.Security;

namespace AccessFlow.Application.Audit;

public sealed class AuditService(
    IAuditLogRepository auditLogRepository,
    IAccessRequestRepository accessRequestRepository,
    IResourceRepository resourceRepository,
    ICurrentUser currentUser)
{
    public async Task<PagedResult<AuditLogDto>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        EnsurePrivileged();
        var items = await auditLogRepository.ListAsync(pageQuery, cancellationToken);

        return new PagedResult<AuditLogDto>(
            items.Items.Select(entry => new AuditLogDto(
                entry.Id,
                entry.Action,
                entry.EntityType,
                entry.EntityId,
                entry.ActorUserId,
                entry.ActorRole,
                entry.OccurredAtUtc,
                entry.Details)).ToArray(),
            items.Page,
            items.PageSize,
            items.TotalCount);
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken)
    {
        EnsureAuthenticated();
        var requestItems = await accessRequestRepository.ListAsync(
            currentUser.Role == UserRole.Employee ? Guid.Parse(currentUser.UserId!) : null,
            false,
            null,
            new PageQuery(1, 100),
            cancellationToken);

        var resourceItems = await resourceRepository.ListAsync(new PageQuery(1, 100), cancellationToken);
        var auditItems = await auditLogRepository.RecentAsync(8, cancellationToken);

        var counts = Enum.GetValues<AccessRequestStatus>()
            .ToDictionary(status => status, status => requestItems.Items.Count(item => item.Status == status));

        return new DashboardDto(
            counts,
            resourceItems.Items.Count(item => item.IsActive),
            auditItems.Select(entry => new AuditLogDto(
                entry.Id,
                entry.Action,
                entry.EntityType,
                entry.EntityId,
                entry.ActorUserId,
                entry.ActorRole,
                entry.OccurredAtUtc,
                entry.Details)).ToArray());
    }

    private void EnsureAuthenticated()
    {
        if (!currentUser.IsAuthenticated)
        {
            throw new SecurityException("Authentication is required.");
        }
    }

    private void EnsurePrivileged()
    {
        EnsureAuthenticated();

        if (currentUser.Role is not (UserRole.Admin or UserRole.Manager))
        {
            throw new SecurityException("Manager or admin role is required.");
        }
    }
}
