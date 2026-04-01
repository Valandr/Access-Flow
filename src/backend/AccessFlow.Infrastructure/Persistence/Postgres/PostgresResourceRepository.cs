using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessFlow.Infrastructure.Persistence.Postgres;

public sealed class PostgresResourceRepository(AccessFlowDbContext dbContext) : IResourceRepository
{
    public async Task<Resource> AddAsync(Resource resource, CancellationToken cancellationToken)
    {
        dbContext.Resources.Add(resource);
        await dbContext.SaveChangesAsync(cancellationToken);
        return resource;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var resource = await dbContext.Resources.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (resource is null)
        {
            return;
        }

        dbContext.Resources.Remove(resource);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Resource?> FindByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return await dbContext.Resources
            .SingleOrDefaultAsync(resource => resource.Code == code.Trim().ToUpperInvariant(), cancellationToken);
    }

    public async Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Resources.SingleOrDefaultAsync(resource => resource.Id == id, cancellationToken);
    }

    public async Task<PagedResult<Resource>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        var query = dbContext.Resources.OrderBy(resource => resource.Code);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageQuery.Page - 1) * pageQuery.PageSize)
            .Take(pageQuery.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<Resource>(items, pageQuery.Page, pageQuery.PageSize, totalCount);
    }

    public async Task<IReadOnlyCollection<Resource>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await dbContext.Resources
            .Where(resource => ids.Contains(resource.Id))
            .OrderBy(resource => resource.Code)
            .ToArrayAsync(cancellationToken);
    }

    public async Task UpdateAsync(Resource resource, CancellationToken cancellationToken)
    {
        dbContext.Resources.Update(resource);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
