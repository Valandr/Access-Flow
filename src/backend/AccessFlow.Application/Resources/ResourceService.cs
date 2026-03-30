using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Application.Contracts;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;
using System.Security;

namespace AccessFlow.Application.Resources;

public sealed class ResourceService(
    IResourceRepository resourceRepository,
    IAuditLogRepository auditLogRepository,
    IResourceCatalogCache resourceCatalogCache,
    IClock clock,
    ICurrentUser currentUser)
{
    public async Task<ResourceDto> CreateAsync(CreateResourceCommand command, CancellationToken cancellationToken)
    {
        EnsureAdmin();

        var existing = await resourceRepository.FindByCodeAsync(command.Code, cancellationToken);

        if (existing is not null)
        {
            throw new DomainRuleViolationException("A resource with the same code already exists.");
        }

        var resource = new Resource(command.Code, command.Name, command.Description, clock.UtcNow.UtcDateTime);
        await resourceRepository.AddAsync(resource, cancellationToken);
        await resourceCatalogCache.InvalidateAsync(cancellationToken);
        await WriteAuditAsync("Resource created", "Resource", resource.Id, $"Resource {resource.Code} created.", cancellationToken);

        return ToDto(resource);
    }

    public async Task<ResourceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        EnsureAuthenticated();
        var resource = await resourceRepository.GetByIdAsync(id, cancellationToken);
        return resource is null ? null : ToDto(resource);
    }

    public async Task<PagedResult<ResourceDto>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        EnsureAuthenticated();
        var cached = await resourceCatalogCache.GetAsync(pageQuery, cancellationToken);

        if (cached is not null)
        {
            return cached;
        }

        var resources = await resourceRepository.ListAsync(pageQuery, cancellationToken);
        var result = new PagedResult<ResourceDto>(resources.Items.Select(ToDto).ToArray(), resources.Page, resources.PageSize, resources.TotalCount);
        await resourceCatalogCache.SetAsync(result, cancellationToken);
        return result;
    }

    public async Task<ResourceDto> UpdateAsync(Guid id, UpdateResourceCommand command, CancellationToken cancellationToken)
    {
        EnsureAdmin();

        var resource = await resourceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainRuleViolationException("Resource not found.");

        var duplicate = await resourceRepository.FindByCodeAsync(command.Code, cancellationToken);

        if (duplicate is not null && duplicate.Id != resource.Id)
        {
            throw new DomainRuleViolationException("A resource with the same code already exists.");
        }

        resource.Update(command.Code, command.Name, command.Description, command.IsActive, clock.UtcNow.UtcDateTime);
        await resourceRepository.UpdateAsync(resource, cancellationToken);
        await resourceCatalogCache.InvalidateAsync(cancellationToken);
        await WriteAuditAsync("Resource updated", "Resource", resource.Id, $"Resource {resource.Code} updated.", cancellationToken);

        return ToDto(resource);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        EnsureAdmin();

        var resource = await resourceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainRuleViolationException("Resource not found.");

        await resourceRepository.DeleteAsync(id, cancellationToken);
        await resourceCatalogCache.InvalidateAsync(cancellationToken);
        await WriteAuditAsync("Resource deleted", "Resource", resource.Id, $"Resource {resource.Code} deleted.", cancellationToken);
    }

    private void EnsureAuthenticated()
    {
        if (!currentUser.IsAuthenticated)
        {
            throw new SecurityException("Authentication is required.");
        }
    }

    private void EnsureAdmin()
    {
        EnsureAuthenticated();

        if (currentUser.Role != UserRole.Admin)
        {
            throw new SecurityException("Admin role is required.");
        }
    }

    private async Task WriteAuditAsync(string action, string entityType, Guid entityId, string details, CancellationToken cancellationToken)
    {
        await auditLogRepository.AddAsync(
            new AuditLogEntry(
                action,
                entityType,
                entityId,
                Guid.Parse(currentUser.UserId!),
                currentUser.Role ?? UserRole.Employee,
                clock.UtcNow.UtcDateTime,
                details),
            cancellationToken);
    }

    private static ResourceDto ToDto(Resource resource)
    {
        return new ResourceDto(
            resource.Id,
            resource.Code,
            resource.Name,
            resource.Description,
            resource.IsActive,
            resource.CreatedAtUtc,
            resource.UpdatedAtUtc);
    }
}
