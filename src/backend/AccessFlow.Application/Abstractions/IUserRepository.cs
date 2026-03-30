using AccessFlow.Domain.Entities;

namespace AccessFlow.Application.Abstractions;

public interface IUserRepository
{
    Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<UserAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<UserAccount>> ListAsync(CancellationToken cancellationToken);
}
