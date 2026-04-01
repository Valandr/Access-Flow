using System.Data;
using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AccessFlow.Infrastructure.Persistence.Postgres;

public sealed class PostgresAccessRequestRepository(AccessFlowDbContext dbContext) : IAccessRequestRepository
{
    public async Task<string> NextRequestNumberAsync(CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var sequence = await dbContext.RequestNumberSequences
            .SingleOrDefaultAsync(item => item.Name == "AccessRequest", cancellationToken);

        if (sequence is null)
        {
            var currentMax = await GetCurrentMaxRequestNumberAsync(cancellationToken);
            sequence = new RequestNumberSequence
            {
                Name = "AccessRequest",
                NextValue = currentMax + 1
            };
            dbContext.RequestNumberSequences.Add(sequence);
        }

        var nextValue = sequence.NextValue;
        sequence.NextValue++;

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return $"AR-{nextValue:000000}";
    }

    public async Task<AccessRequest> AddAsync(AccessRequest accessRequest, CancellationToken cancellationToken)
    {
        dbContext.AccessRequests.Add(accessRequest);
        await dbContext.SaveChangesAsync(cancellationToken);
        return accessRequest;
    }

    public async Task<AccessRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var accessRequest = await dbContext.AccessRequests
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (accessRequest is null)
        {
            return null;
        }

        await LoadHistoryAsync([accessRequest], cancellationToken);
        return accessRequest;
    }

    public async Task<PagedResult<AccessRequest>> ListAsync(
        Guid? employeeId,
        bool reviewQueueOnly,
        AccessRequestStatus? status,
        PageQuery pageQuery,
        CancellationToken cancellationToken)
    {
        var query = dbContext.AccessRequests.AsQueryable();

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

        query = query.OrderByDescending(item => item.UpdatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageQuery.Page - 1) * pageQuery.PageSize)
            .Take(pageQuery.PageSize)
            .ToArrayAsync(cancellationToken);

        await LoadHistoryAsync(items, cancellationToken);

        return new PagedResult<AccessRequest>(items, pageQuery.Page, pageQuery.PageSize, totalCount);
    }

    public async Task UpdateAsync(AccessRequest accessRequest, CancellationToken cancellationToken)
    {
        dbContext.AccessRequests.Update(accessRequest);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveHistoryAsync(IReadOnlyCollection<AccessRequestHistoryEntry> historyEntries, CancellationToken cancellationToken)
    {
        if (historyEntries.Count == 0)
        {
            return;
        }

        dbContext.AccessRequestHistory.AddRange(historyEntries);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task LoadHistoryAsync(IReadOnlyCollection<AccessRequest> requests, CancellationToken cancellationToken)
    {
        if (requests.Count == 0)
        {
            return;
        }

        var requestIds = requests.Select(item => item.Id).ToArray();
        var historyEntries = await dbContext.AccessRequestHistory
            .Where(entry => requestIds.Contains(entry.AccessRequestId))
            .OrderBy(entry => entry.OccurredAtUtc)
            .ToArrayAsync(cancellationToken);

        foreach (var request in requests)
        {
            request.LoadHistory(historyEntries.Where(entry => entry.AccessRequestId == request.Id));
        }
    }

    private async Task<int> GetCurrentMaxRequestNumberAsync(CancellationToken cancellationToken)
    {
        var latestRequestNumber = await dbContext.AccessRequests
            .OrderByDescending(item => item.RequestNumber)
            .Select(item => item.RequestNumber)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(latestRequestNumber))
        {
            return 1000;
        }

        var numericPart = latestRequestNumber.Replace("AR-", string.Empty, StringComparison.OrdinalIgnoreCase);
        return int.TryParse(numericPart, out var currentValue) ? currentValue : 1000;
    }
}
