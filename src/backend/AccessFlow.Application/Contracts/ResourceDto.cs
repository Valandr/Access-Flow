namespace AccessFlow.Application.Contracts;

public sealed record ResourceDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
