using AccessFlow.Domain.Enums;

namespace AccessFlow.Application.Contracts;

public sealed record UserSummary(
    Guid Id,
    string Email,
    string FullName,
    UserRole Role);
