using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;

namespace AccessFlow.Infrastructure.Persistence.InMemory;

public sealed class InMemoryAccessRequestRepository(InMemoryDataStore dataStore) : IAccessRequestRepository
{
    public Task<AccessRequest> AddAsync(AccessRequest accessRequest, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.AccessRequests[accessRequest.Id] = accessRequest;
            return Task.FromResult(AttachHistory(accessRequest));
        }
    }

    public Task<AccessRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.AccessRequests.TryGetValue(id, out var accessRequest);
            return Task.FromResult(accessRequest is null ? null : AttachHistory(accessRequest));
        }
    }

    public Task<PagedResult<AccessRequest>> ListAsync(
        Guid? employeeId,
        bool reviewQueueOnly,
        AccessRequestStatus? status,
        PageQuery pageQuery,
        CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            IEnumerable<AccessRequest> query = dataStore.AccessRequests.Values;

            if (employeeId.HasValue)
            {
                query = query.Where(item => item.EmployeeId == employeeId.Value);
            }

            if (reviewQueueOnly)
            {
                query = query.Where(item => item.Status == AccessRequestStatus.Submitted);
            }

            if (status.HasValue)
            {
                query = query.Where(item => item.Status == status.Value);
            }

            var ordered = query.OrderByDescending(item => item.UpdatedAtUtc).ToArray();
            var items = ordered.Skip((pageQuery.Page - 1) * pageQuery.PageSize).Take(pageQuery.PageSize).Select(AttachHistory).ToArray();
            return Task.FromResult(new PagedResult<AccessRequest>(items, pageQuery.Page, pageQuery.PageSize, ordered.Length));
        }
    }

    public Task<string> NextRequestNumberAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(dataStore.NextRequestNumber());
    }

    public Task SaveHistoryAsync(IReadOnlyCollection<AccessRequestHistoryEntry> historyEntries, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.AccessRequestHistory.AddRange(historyEntries);
            return Task.CompletedTask;
        }
    }

    public Task UpdateAsync(AccessRequest accessRequest, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.AccessRequests[accessRequest.Id] = accessRequest;
            return Task.CompletedTask;
        }
    }

    private AccessRequest AttachHistory(AccessRequest accessRequest)
    {
        accessRequest.LoadHistory(dataStore.AccessRequestHistory.Where(entry => entry.AccessRequestId == accessRequest.Id));
        return accessRequest;
    }
}
