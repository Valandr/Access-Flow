using AccessFlow.Application.Abstractions;
using AccessFlow.Domain.Entities;

namespace AccessFlow.Infrastructure.Persistence.InMemory;

public sealed class InMemoryUserRepository(InMemoryDataStore dataStore) : IUserRepository
{
    public Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            return Task.FromResult(dataStore.Users.Values.SingleOrDefault(user =>
                string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public Task<UserAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            dataStore.Users.TryGetValue(id, out var user);
            return Task.FromResult(user);
        }
    }

    public Task<IReadOnlyCollection<UserAccount>> ListAsync(CancellationToken cancellationToken)
    {
        lock (dataStore.SyncRoot)
        {
            return Task.FromResult<IReadOnlyCollection<UserAccount>>(dataStore.Users.Values.OrderBy(user => user.FullName).ToArray());
        }
    }
}
