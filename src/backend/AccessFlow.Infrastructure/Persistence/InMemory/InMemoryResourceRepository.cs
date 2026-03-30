using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;

namespace AccessFlow.Infrastructure.Persistence.InMemory;

public sealed class InMemoryResourceRepository(InMemoryDataStore dataStore) : IResourceRepository
{
    public Task<Resource> AddAsync(Resource resource, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.Resources[resource.Id] = resource;
            return Task.FromResult(resource);
        }
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.Resources.Remove(id);
            return Task.CompletedTask;
        }
    }

    public Task<Resource?> FindByCodeAsync(string code, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            return Task.FromResult(dataStore.Resources.Values.SingleOrDefault(resource =>
                string.Equals(resource.Code, code, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.Resources.TryGetValue(id, out var resource);
            return Task.FromResult(resource);
        }
    }

    public Task<PagedResult<Resource>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            var ordered = dataStore.Resources.Values.OrderBy(resource => resource.Code).ToArray();
            var items = ordered.Skip((pageQuery.Page - 1) * pageQuery.PageSize).Take(pageQuery.PageSize).ToArray();
            return Task.FromResult(new PagedResult<Resource>(items, pageQuery.Page, pageQuery.PageSize, ordered.Length));
        }
    }

    public Task<IReadOnlyCollection<Resource>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            IReadOnlyCollection<Resource> items = dataStore.Resources.Values
                .Where(resource => ids.Contains(resource.Id))
                .OrderBy(resource => resource.Code)
                .ToArray();
            return Task.FromResult(items);
        }
    }

    public Task UpdateAsync(Resource resource, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.Resources[resource.Id] = resource;
            return Task.CompletedTask;
        }
    }
}
