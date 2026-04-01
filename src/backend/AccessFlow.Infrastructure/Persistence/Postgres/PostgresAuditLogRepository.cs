using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessFlow.Infrastructure.Persistence.Postgres;

public sealed class PostgresAuditLogRepository(AccessFlowDbContext dbContext) : IAuditLogRepository
{
    public async Task AddAsync(AuditLogEntry entry, CancellationToken cancellationToken)
    {
        dbContext.AuditLogs.Add(entry);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<AuditLogEntry>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        var query = dbContext.AuditLogs.OrderByDescending(entry => entry.OccurredAtUtc);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageQuery.Page - 1) * pageQuery.PageSize)
            .Take(pageQuery.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<AuditLogEntry>(items, pageQuery.Page, pageQuery.PageSize, totalCount);
    }

    public async Task<IReadOnlyCollection<AuditLogEntry>> RecentAsync(int count, CancellationToken cancellationToken)
    {
        return await dbContext.AuditLogs
            .OrderByDescending(entry => entry.OccurredAtUtc)
            .Take(count)
            .ToArrayAsync(cancellationToken);
    }
}
