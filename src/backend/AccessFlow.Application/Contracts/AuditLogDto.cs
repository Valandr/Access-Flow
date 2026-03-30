using AccessFlow.Domain.Enums;

namespace AccessFlow.Application.Contracts;

public sealed record AuditLogDto(
    Guid Id,
    string Action,
    string EntityType,
    Guid EntityId,
    Guid ActorUserId,
    UserRole ActorRole,
    DateTime OccurredAtUtc,
    string Details);
