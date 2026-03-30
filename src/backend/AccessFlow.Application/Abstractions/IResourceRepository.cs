using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;

namespace AccessFlow.Application.Abstractions;

public interface IResourceRepository
{
    Task<Resource> AddAsync(Resource resource, CancellationToken cancellationToken);

    Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Resource?> FindByCodeAsync(string code, CancellationToken cancellationToken);

    Task<PagedResult<Resource>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Resource>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task UpdateAsync(Resource resource, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
