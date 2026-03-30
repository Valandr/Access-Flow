using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;

namespace AccessFlow.Application.Abstractions;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLogEntry entry, CancellationToken cancellationToken);

    Task<PagedResult<AuditLogEntry>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<AuditLogEntry>> RecentAsync(int count, CancellationToken cancellationToken);
}
