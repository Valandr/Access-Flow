using AccessFlow.Application.Common;
using AccessFlow.Application.Contracts;

namespace AccessFlow.Application.Abstractions;

public interface IResourceCatalogCache
{
    Task<PagedResult<ResourceDto>?> GetAsync(PageQuery pageQuery, CancellationToken cancellationToken);

    Task SetAsync(PagedResult<ResourceDto> resources, CancellationToken cancellationToken);

    Task InvalidateAsync(CancellationToken cancellationToken);
}
