using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Application.Contracts;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;
using System.Security;

namespace AccessFlow.Application.AccessRequests;

public sealed class AccessRequestService(
    IAccessRequestRepository accessRequestRepository,
    IUserRepository userRepository,
    IResourceRepository resourceRepository,
    IAuditLogRepository auditLogRepository,
    IClock clock,
    ICurrentUser currentUser)
{
    public async Task<AccessRequestDto> CreateAsync(CreateAccessRequestCommand command, CancellationToken cancellationToken)
    {
        var actor = await GetCurrentUserAsync(cancellationToken);
        EnsureDefinedIdentifier(command.ResourceId, nameof(command.ResourceId));
        var resource = await resourceRepository.GetByIdAsync(command.ResourceId, cancellationToken)
            ?? throw new DomainRuleViolationException("Resource not found.");

        if (!resource.IsActive)
        {
            throw new DomainRuleViolationException("Inactive resources cannot be requested.");
        }

        var requestNumber = await accessRequestRepository.NextRequestNumberAsync(cancellationToken);
        var accessRequest = new AccessRequest(requestNumber, actor.Id, resource.Id, command.BusinessJustification, clock.UtcNow.UtcDateTime, actor.Role);
        await accessRequestRepository.AddAsync(accessRequest, cancellationToken);
        await accessRequestRepository.SaveHistoryAsync(accessRequest.FlushHistory(), cancellationToken);
        await WriteAuditAsync("Access request created", accessRequest.Id, $"Draft {accessRequest.RequestNumber} created.", cancellationToken);

        return await BuildDtoAsync(accessRequest, actor, resource, cancellationToken);
    }

    public async Task<AccessRequestDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var actor = await GetCurrentUserAsync(cancellationToken);
        var accessRequest = await accessRequestRepository.GetByIdAsync(id, cancellationToken);

        if (accessRequest is null)
        {
            return null;
        }

        EnsureCanRead(actor, accessRequest);
        var resource = await resourceRepository.GetByIdAsync(accessRequest.ResourceId, cancellationToken)
            ?? throw new DomainRuleViolationException("Resource not found.");
        var employee = await userRepository.GetByIdAsync(accessRequest.EmployeeId, cancellationToken)
            ?? throw new DomainRuleViolationException("Request owner not found.");

        return await BuildDtoAsync(accessRequest, employee, resource, cancellationToken);
    }

    public async Task<PagedResult<AccessRequestDto>> ListAsync(ListAccessRequestsQuery query, CancellationToken cancellationToken)
    {
        var actor = await GetCurrentUserAsync(cancellationToken);
        var requestedStatus = ParseStatus(query.Status);
        var employeeId = actor.Role == UserRole.Employee ? actor.Id : (Guid?)null;
        var reviewQueueOnly = actor.Role == UserRole.Manager;

        var requests = await accessRequestRepository.ListAsync(employeeId, reviewQueueOnly, requestedStatus, query.PageQuery, cancellationToken);
        var users = (await userRepository.ListAsync(cancellationToken)).ToDictionary(user => user.Id);
        var resourceIds = requests.Items
            .Select(request => request.ResourceId)
            .Distinct()
            .ToArray();
        var resources = (await resourceRepository.ListByIdsAsync(resourceIds, cancellationToken)).ToDictionary(resource => resource.Id);

        var items = requests.Items.Select(request =>
        {
            var employee = users[request.EmployeeId];
            var resource = resources.TryGetValue(request.ResourceId, out var mappedResource)
                ? mappedResource
                : throw new DomainRuleViolationException("Resource not found.");
            return ToDto(request, employee, resource);
        }).ToArray();

        return new PagedResult<AccessRequestDto>(items, requests.Page, requests.PageSize, requests.TotalCount);
    }

    public async Task<AccessRequestDto> UpdateDraftAsync(Guid id, UpdateAccessRequestDraftCommand command, CancellationToken cancellationToken)
    {
        var actor = await GetCurrentUserAsync(cancellationToken);
        var accessRequest = await accessRequestRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainRuleViolationException("Access request not found.");

        accessRequest.UpdateDraft(actor.Id, command.BusinessJustification, clock.UtcNow.UtcDateTime);
        await accessRequestRepository.UpdateAsync(accessRequest, cancellationToken);
        await accessRequestRepository.SaveHistoryAsync(accessRequest.FlushHistory(), cancellationToken);
        await WriteAuditAsync("Access request updated", accessRequest.Id, $"Draft {accessRequest.RequestNumber} updated.", cancellationToken);

        var resource = await resourceRepository.GetByIdAsync(accessRequest.ResourceId, cancellationToken)
            ?? throw new DomainRuleViolationException("Resource not found.");
        return await BuildDtoAsync(accessRequest, actor, resource, cancellationToken);
    }

    public Task<AccessRequestDto> SubmitAsync(Guid id, CancellationToken cancellationToken)
    {
        return ChangeStatusAsync(id, "Access request submitted", "submitted", (request, actor) =>
            request.Submit(actor.Id, actor.Role, clock.UtcNow.UtcDateTime), cancellationToken);
    }

    public Task<AccessRequestDto> ApproveAsync(Guid id, ApproveAccessRequestCommand command, CancellationToken cancellationToken)
    {
        return ChangeStatusAsync(id, "Access request approved", "approved", (request, actor) =>
            request.Approve(actor.Id, actor.Role, clock.UtcNow.UtcDateTime, command.Comment), cancellationToken);
    }

    public Task<AccessRequestDto> RejectAsync(Guid id, RejectAccessRequestCommand command, CancellationToken cancellationToken)
    {
        return ChangeStatusAsync(id, "Access request rejected", "rejected", (request, actor) =>
            request.Reject(actor.Id, actor.Role, clock.UtcNow.UtcDateTime, command.Comment), cancellationToken);
    }

    public Task<AccessRequestDto> CancelAsync(Guid id, CancelAccessRequestCommand command, CancellationToken cancellationToken)
    {
        return ChangeStatusAsync(id, "Access request cancelled", "cancelled", (request, actor) =>
            request.Cancel(actor.Id, actor.Role, clock.UtcNow.UtcDateTime, command.Comment), cancellationToken);
    }

    private async Task<AccessRequestDto> ChangeStatusAsync(
        Guid id,
        string auditAction,
        string statusVerb,
        Action<AccessRequest, Domain.Entities.UserAccount> change,
        CancellationToken cancellationToken)
    {
        var actor = await GetCurrentUserAsync(cancellationToken);
        var accessRequest = await accessRequestRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainRuleViolationException("Access request not found.");

        change(accessRequest, actor);
        await accessRequestRepository.UpdateAsync(accessRequest, cancellationToken);
        await accessRequestRepository.SaveHistoryAsync(accessRequest.FlushHistory(), cancellationToken);
        await WriteAuditAsync(auditAction, accessRequest.Id, $"Request {accessRequest.RequestNumber} {statusVerb}.", cancellationToken);

        var resource = await resourceRepository.GetByIdAsync(accessRequest.ResourceId, cancellationToken)
            ?? throw new DomainRuleViolationException("Resource not found.");
        var employee = await userRepository.GetByIdAsync(accessRequest.EmployeeId, cancellationToken)
            ?? throw new DomainRuleViolationException("Request owner not found.");

        return await BuildDtoAsync(accessRequest, employee, resource, cancellationToken);
    }

    private async Task<Domain.Entities.UserAccount> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated || !Guid.TryParse(currentUser.UserId, out var userId))
        {
            throw new SecurityException("Authentication is required.");
        }

        return await userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new SecurityException("Current user not found.");
    }

    private static AccessRequestStatus? ParseStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        if (Enum.TryParse<AccessRequestStatus>(status, true, out var parsed))
        {
            return parsed;
        }

        throw new DomainRuleViolationException("Unknown request status filter.");
    }

    private static void EnsureCanRead(Domain.Entities.UserAccount actor, AccessRequest request)
    {
        if (actor.Role == UserRole.Employee && request.EmployeeId != actor.Id)
        {
            throw new SecurityException("Employees can only read their own requests.");
        }
    }

    private static void EnsureDefinedIdentifier(Guid id, string paramName)
    {
        if (id == Guid.Empty)
        {
            throw new DomainRuleViolationException($"{paramName} is required.");
        }
    }

    private async Task<AccessRequestDto> BuildDtoAsync(
        AccessRequest request,
        Domain.Entities.UserAccount employee,
        Resource resource,
        CancellationToken cancellationToken)
    {
        var persisted = await accessRequestRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? request;
        return ToDto(persisted, employee, resource);
    }

    private static AccessRequestDto ToDto(AccessRequest request, Domain.Entities.UserAccount employee, Resource resource)
    {
        return new AccessRequestDto(
            request.Id,
            request.RequestNumber,
            employee.Id,
            employee.Email,
            employee.FullName,
            resource.Id,
            resource.Code,
            resource.Name,
            request.BusinessJustification,
            request.Status,
            request.CreatedAtUtc,
            request.UpdatedAtUtc,
            request.SubmittedAtUtc,
            request.ReviewedAtUtc,
            request.ReviewComment,
            request.History.Select(entry => new AccessRequestHistoryDto(
                entry.Id,
                entry.Action,
                entry.PerformedByUserId,
                entry.PerformedByRole,
                entry.OccurredAtUtc,
                entry.FromStatus,
                entry.ToStatus,
                entry.Comment)).ToArray());
    }

    private async Task WriteAuditAsync(string action, Guid entityId, string details, CancellationToken cancellationToken)
    {
        await auditLogRepository.AddAsync(
            new AuditLogEntry(
                action,
                "AccessRequest",
                entityId,
                Guid.Parse(currentUser.UserId!),
                currentUser.Role ?? UserRole.Employee,
                clock.UtcNow.UtcDateTime,
                details),
            cancellationToken);
    }
}
