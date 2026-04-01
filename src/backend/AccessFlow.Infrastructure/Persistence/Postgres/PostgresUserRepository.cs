using AccessFlow.Application.Abstractions;
using AccessFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessFlow.Infrastructure.Persistence.Postgres;

public sealed class PostgresUserRepository(AccessFlowDbContext dbContext) : IUserRepository
{
    public async Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .SingleOrDefaultAsync(user => user.Email == email.Trim().ToLowerInvariant(), cancellationToken);
    }

    public async Task<UserAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<UserAccount>> ListAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .OrderBy(user => user.FullName)
            .ToArrayAsync(cancellationToken);
    }
}
