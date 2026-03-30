using AccessFlow.Application.Abstractions;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;
using AccessFlow.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace AccessFlow.Infrastructure.Persistence;

public sealed class AccessFlowDbInitializer(
    AccessFlowDbContext dbContext,
    InfrastructureOptions options,
    IPasswordHasher passwordHasher)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await ApplySchemaAsync(cancellationToken);
        await SeedDemoDataAsync(cancellationToken);
    }

    public async Task ApplySchemaAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
        await EnsureRequestNumberSequenceAsync(cancellationToken);
    }

    public async Task SeedDemoDataAsync(CancellationToken cancellationToken = default)
    {
        if (!options.SeedDemoData)
        {
            return;
        }

        if (!await dbContext.Users.AnyAsync(cancellationToken))
        {
            dbContext.Users.AddRange(
                new UserAccount("admin@accessflow.local", "Alice Admin", UserRole.Admin, passwordHasher.Hash("Admin123!")),
                new UserAccount("manager@accessflow.local", "Mona Manager", UserRole.Manager, passwordHasher.Hash("Manager123!")),
                new UserAccount("employee@accessflow.local", "Ethan Employee", UserRole.Employee, passwordHasher.Hash("Employee123!")));
        }

        if (!await dbContext.Resources.AnyAsync(cancellationToken))
        {
            var now = DateTime.UtcNow;

            dbContext.Resources.AddRange(
                new Resource("PAYROLL", "Payroll Platform", "Salary processing and employee compensation records.", now),
                new Resource("CRM", "Sales CRM", "Customer lifecycle and contract visibility.", now),
                new Resource("BI", "Business Analytics", "Cross-functional reporting workspace.", now));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRequestNumberSequenceAsync(CancellationToken cancellationToken)
    {
        var sequence = await dbContext.RequestNumberSequences
            .SingleOrDefaultAsync(item => item.Name == "AccessRequest", cancellationToken);

        if (sequence is not null)
        {
            return;
        }

        dbContext.RequestNumberSequences.Add(new RequestNumberSequence
        {
            Name = "AccessRequest",
            NextValue = 1001
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
