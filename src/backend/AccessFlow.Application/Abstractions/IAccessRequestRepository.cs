using AccessFlow.Application.Common;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;

namespace AccessFlow.Application.Abstractions;

public interface IAccessRequestRepository
{
    Task<string> NextRequestNumberAsync(CancellationToken cancellationToken);

    Task<AccessRequest> AddAsync(AccessRequest accessRequest, CancellationToken cancellationToken);

    Task<AccessRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<AccessRequest>> ListAsync(
        Guid? employeeId,
        bool reviewQueueOnly,
        AccessRequestStatus? status,
        PageQuery pageQuery,
        CancellationToken cancellationToken);

    Task UpdateAsync(AccessRequest accessRequest, CancellationToken cancellationToken);

    Task SaveHistoryAsync(IReadOnlyCollection<AccessRequestHistoryEntry> historyEntries, CancellationToken cancellationToken);
}
