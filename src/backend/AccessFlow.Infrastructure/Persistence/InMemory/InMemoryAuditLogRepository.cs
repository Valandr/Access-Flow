using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;

namespace AccessFlow.Infrastructure.Persistence.InMemory;

public sealed class InMemoryAuditLogRepository(InMemoryDataStore dataStore) : IAuditLogRepository
{
    public Task AddAsync(AuditLogEntry entry, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.AuditLogs.Add(entry);
            return Task.CompletedTask;
        }
    }

    public Task<PagedResult<AuditLogEntry>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            var ordered = dataStore.AuditLogs.OrderByDescending(entry => entry.OccurredAtUtc).ToArray();
            var items = ordered.Skip((pageQuery.Page - 1) * pageQuery.PageSize).Take(pageQuery.PageSize).ToArray();
            return Task.FromResult(new PagedResult<AuditLogEntry>(items, pageQuery.Page, pageQuery.PageSize, ordered.Length));
        }
    }

    public Task<IReadOnlyCollection<AuditLogEntry>> RecentAsync(int count, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            return Task.FromResult<IReadOnlyCollection<AuditLogEntry>>(dataStore.AuditLogs
                .OrderByDescending(entry => entry.OccurredAtUtc)
                .Take(count)
                .ToArray());
        }
    }
}
